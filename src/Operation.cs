using System;
using System.Diagnostics;

namespace Workspace.__WsNamespacePrefix.__WsAssemblyName
{
    // One boundary per public operation. Never forward a raw message or parameter to the log.
    public static class Operation
    {
        public static T Execute<T>(string operation, Func<T> body, Action<string> write, bool traceSuccess = false)
        {
            ArgumentNullException.ThrowIfNull(body);
            ArgumentNullException.ThrowIfNull(write);
            // Do not turn caller-controlled strings into log fields.
            string route = operation switch {
                "DataSet" or "XFBR" or "DynamicView" or "Factory" or "Demo" => operation,
                _ => "Other"
            };
            var correlation = Guid.NewGuid().ToString("N");
            long start = Stopwatch.GetTimestamp();

            void Log(string outcome, string kind)
            {
                try
                {
                    long ms = (long)Stopwatch.GetElapsedTime(start).TotalMilliseconds;
                    write(FormattableString.Invariant($"ArceoReporting id={correlation} route={route} result={outcome} kind={kind} ms={ms}"));
                }
                catch (Exception)
                {
                    // A broken diagnostic sink must not mask the business failure or change the result.
                }
            }

            try
            {
                T value = body();
                if (traceSuccess) Log("ok", "none");
                return value;
            }
            catch (Exception error)
            {
                string kind = error is ArgumentException ? "input" : "execution";
                Log("error", kind);
                // No inner exception across the user-facing boundary: it can contain member names or SQL.
                string hint = kind == "input" ? "Check the report parameters." : "Contact the reporting administrator.";
                throw new ReportingFault(correlation, hint);
            }
        }
    }

    public sealed class ReportingFault : Exception
    {
        public string CorrelationId { get; }

        internal ReportingFault(string id, string hint)
            : base($"ArceoReporting: {hint} Reference: {id}.")
        {
            CorrelationId = id;
        }
    }
}
