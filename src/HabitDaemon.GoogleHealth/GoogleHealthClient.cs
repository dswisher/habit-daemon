// Copyright (c) Doug Swisher. All Rights Reserved.
// Licensed under the MIT License. See LICENSE.md in the project root for license information.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace HabitDaemon.GoogleHealth
{
    public sealed record ExerciseSession(DateTimeOffset Start, string ActivityType, string? Duration);

    public sealed class GoogleHealthClient(HttpClient httpClient, string clientId, string clientSecret)
    {
        private const string Scope = "https://www.googleapis.com/auth/googlehealth.activity_and_fitness.readonly";
        private const string RedirectUri = "https://www.google.com";


        public Uri CreateAuthorizationUri(string state)
        {
            var query = new Dictionary<string, string>
            {
                ["client_id"] = clientId,
                ["redirect_uri"] = RedirectUri,
                ["response_type"] = "code",
                ["scope"] = Scope,
                ["state"] = state,
                ["access_type"] = "online"
            };
            return new Uri("https://accounts.google.com/o/oauth2/v2/auth?" + FormEncode(query));
        }


        public async Task<string> ExchangeCodeAsync(string code, CancellationToken cancellationToken)
        {
            using var content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["code"] = code,
                ["client_id"] = clientId,
                ["client_secret"] = clientSecret,
                ["redirect_uri"] = RedirectUri,
                ["grant_type"] = "authorization_code"
            });
            using var response = await httpClient.PostAsync(
                "https://oauth2.googleapis.com/token", content, cancellationToken).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                throw new GoogleHealthAuthenticationException(
                    $"Authorization failed (HTTP {(int)response.StatusCode}). Check consent, test-user access, and credentials.");
            }

            using var document = await JsonDocument.ParseAsync(
                await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false),
                cancellationToken: cancellationToken).ConfigureAwait(false);
            if (!document.RootElement.TryGetProperty("access_token", out var token) ||
                string.IsNullOrWhiteSpace(token.GetString()))
            {
                throw new GoogleHealthRequestException("Authorization response did not include an access token.");
            }

            return token.GetString()!;
        }


        public async Task<IReadOnlyList<ExerciseSession>> GetSessionsAsync(
            string accessToken, DateOnly localDate, TimeZoneInfo timeZone, CancellationToken cancellationToken)
        {
            var start = localDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
            var end = localDate.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
            var filter = $"exercise.interval.civil_start_time >= \"{start:yyyy-MM-dd'T'HH:mm:ss}\" AND " +
                         $"exercise.interval.civil_start_time < \"{end:yyyy-MM-dd'T'HH:mm:ss}\"";
            var sessions = new List<ExerciseSession>();
            string? pageToken = null;
            do
            {
                var query = new Dictionary<string, string> { ["filter"] = filter };
                if (pageToken is not null)
                {
                    query["pageToken"] = pageToken;
                }

                using var request = new HttpRequestMessage(HttpMethod.Get,
                    "https://health.googleapis.com/v4/users/me/dataTypes/exercise/dataPoints:reconcile?" +
                    FormEncode(query));
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                using var response = await httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
                if (response.StatusCode is System.Net.HttpStatusCode.Unauthorized or
                    System.Net.HttpStatusCode.Forbidden)
                {
                    throw new GoogleHealthAuthenticationException(
                        $"Google Health denied access (HTTP {(int)response.StatusCode}). Reauthorize and check the read scope.");
                }

                if (!response.IsSuccessStatusCode)
                {
                    throw new GoogleHealthRequestException(
                        $"Exercise query failed (HTTP {(int)response.StatusCode}).");
                }

                using var document = await JsonDocument.ParseAsync(
                    await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false),
                    cancellationToken: cancellationToken).ConfigureAwait(false);
                if (!document.RootElement.TryGetProperty("dataPoints", out var points) ||
                    points.ValueKind != JsonValueKind.Array)
                {
                    throw new GoogleHealthRequestException("Exercise response was incomplete or invalid.");
                }

                foreach (var point in points.EnumerateArray())
                {
                    if (!point.TryGetProperty("exercise", out var exercise) ||
                        !exercise.TryGetProperty("interval", out var interval) ||
                        !interval.TryGetProperty("startTime", out var startTime) ||
                        !DateTimeOffset.TryParse(startTime.GetString(), CultureInfo.InvariantCulture,
                            DateTimeStyles.AssumeUniversal, out var timestamp))
                    {
                        throw new GoogleHealthRequestException("Exercise response contained a session without a valid start time.");
                    }

                    if (TimeZoneInfo.ConvertTime(timestamp, timeZone).Date ==
                        localDate.ToDateTime(TimeOnly.MinValue).Date)
                    {
                        var activity = exercise.TryGetProperty("exerciseType", out var type)
                            ? type.GetString() ?? "Unknown activity"
                            : "Unknown activity";
                        var duration = exercise.TryGetProperty("activeDuration", out var activeDuration)
                            ? activeDuration.GetString()
                            : null;
                        sessions.Add(new ExerciseSession(timestamp, activity, duration));
                    }
                }

                pageToken = document.RootElement.TryGetProperty("nextPageToken", out var next)
                    ? next.GetString()
                    : null;
            } while (!string.IsNullOrEmpty(pageToken));

            return sessions;
        }


        private static string FormEncode(IEnumerable<KeyValuePair<string, string>> values)
        {
            var parts = new List<string>();
            foreach (var pair in values)
            {
                parts.Add(Uri.EscapeDataString(pair.Key) + "=" + Uri.EscapeDataString(pair.Value));
            }

            return string.Join("&", parts);
        }
    }

    public sealed class GoogleHealthRequestException(string message) : Exception(message);

    public sealed class GoogleHealthAuthenticationException(string message) : Exception(message);
}
