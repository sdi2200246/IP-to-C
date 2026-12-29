using ExpressYourself.Infrastructure.Ip2c;
using System.Net;

namespace ExpressYourself.Infrastructure.UnitTests.GateWayIp2c
{
    public class Ip2cResiliencePoliciesTests
    {
        [Fact(DisplayName = "Retries 3 times on failure (4 total attempts)")]
        public async Task Retry_OnServerError_Attempts4TimesTotal()
        {
            // Arrange: handler που αποτυγχάνει ΠΑΝΤΑ, μετράει τις κλήσεις
            var attempts = 0;
            var policy = Ip2cResiliencePolicies.Combined();

            // Act
            var result = await policy.ExecuteAsync(() =>
            {
                attempts++;
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.InternalServerError));
            });

            // Assert: 1 αρχική + 3 retries = 4
            Assert.Equal(4, attempts);
            Assert.Equal(HttpStatusCode.InternalServerError, result.StatusCode);
        }

        [Fact(DisplayName = "Succeeds without retry when the call works")]
        public async Task Retry_OnSuccess_AttemptsOnlyOnce()
        {
            var attempts = 0;
            var policy = Ip2cResiliencePolicies.Combined();

            var result = await policy.ExecuteAsync(() =>
            {
                attempts++;
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
            });

            Assert.Equal(1, attempts);              // κανένα retry σε επιτυχία
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
        }

        [Fact(DisplayName = "Recovers when a retry succeeds")]
        public async Task Retry_FailsTwiceThenSucceeds_ReturnsSuccess()
        {
            var attempts = 0;
            var policy = Ip2cResiliencePolicies.Combined();

            var result = await policy.ExecuteAsync(() =>
            {
                attempts++;
                var status = attempts < 3
                    ? HttpStatusCode.InternalServerError   // 1η & 2η: αποτυχία
                    : HttpStatusCode.OK;                    // 3η: επιτυχία
                return Task.FromResult(new HttpResponseMessage(status));
            });

            Assert.Equal(3, attempts);
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);   // το retry ΕΣΩΣΕ το call
        }

        [Fact(DisplayName = "Hung call gets cut by timeout and retried — succeeds on 2nd attempt")]
        public async Task Timeout_HungFirstCall_RetriesAndSucceeds()
        {
            var attempts = 0;
            var policy = Ip2cResiliencePolicies.Combined();

            var result = await policy.ExecuteAsync(async ct =>
            {
                attempts++;

                if (attempts == 1)
                {
                    // 1ο attempt: "κρεμασμένο" call — δεν απαντάει ποτέ μόνο του.
                    // Το timeout policy θα κάνει cancel το ct στα 10" και θα το κόψει.
                    await Task.Delay(Timeout.Infinite, ct);
                }

                // 2ο attempt: το service "συνήλθε" — κανονική απάντηση
                return new HttpResponseMessage(HttpStatusCode.OK);
            }, CancellationToken.None);

            // Το retry ΕΣΩΣΕ το call: 2 attempts, επιτυχία, κανένα exception προς τα έξω
            Assert.Equal(2, attempts);
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
        }
    }
}