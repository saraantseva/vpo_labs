using Microsoft.Playwright;
using NUnit.Framework;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Net.Http;
using System;
using System.IO;
using System.Threading;

namespace Blogers.AutomationTests
{
    public class ApiFixture : IDisposable
    {
        private Process _process;
        public string BaseUrl { get; } = "http://127.0.0.1:5056";

        public ApiFixture()
        {
            var solutionDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../"));
            var apiPath = Path.Combine(solutionDir, "Blogers.API", "Blogers.API.csproj");

            _process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "dotnet",
                    Arguments = $"run --project \"{apiPath}\" --urls {BaseUrl}",
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };
            _process.Start();

            var client = new HttpClient();
            bool isReady = false;
            for (int i = 0; i < 30; i++)
            {
                try
                {
                    var response = client.GetAsync($"{BaseUrl}/api/blogers").Result;
                    if (response.IsSuccessStatusCode)
                    {
                        isReady = true;
                        break;
                    }
                }
                catch { }
                Thread.Sleep(1000);
            }

            if (!isReady)
            {
                throw new Exception("API не запустился за 30 секунд. Проверь путь к проекту Blogers.API.");
            }
        }

        public void Dispose()
        {
            if (_process != null && !_process.HasExited)
            {
                _process.Kill();
                _process.Dispose();
            }
        }
    }

    [TestFixture]
    public class ApiTests
    {
        private IPlaywright _playwright;
        private IAPIRequestContext _request;
        private ApiFixture _apiFixture;

        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            _apiFixture = new ApiFixture();
        }

        [SetUp]
        public async Task Setup()
        {
            _playwright = await Playwright.CreateAsync();
            _request = await _playwright.APIRequest.NewContextAsync(new APIRequestNewContextOptions
            {
                BaseURL = _apiFixture.BaseUrl + "/api/"
            });
        }

        [Test]
        public async Task GetBlogers_ReturnsSuccessAndData()
        {
            var response = await _request.GetAsync("blogers");
            Assert.That(response.Status, Is.EqualTo(200));
            var body = await response.TextAsync();
            Assert.That(body, Does.Contain("["));
        }

        [Test]
        public async Task GetInvalidBloger_ReturnsNotFound()
        {
            var response = await _request.GetAsync("blogers/9999");
            Assert.That(response.Status, Is.EqualTo(404));
        }

        [Test]
        public async Task CreateBloger_ReturnsSuccess()
        {
            var uniqueNick = "test_api_" + DateTime.Now.Ticks.ToString().Substring(10);
            var payload = new
            {
                name = "Автотест",
                dateOfBirth = "2000-01-01T00:00:00",
                nickname = uniqueNick,
                followersNumber = 100
            };

            var response = await _request.PostAsync("blogers", new APIRequestContextOptions
            {
                DataObject = payload
            });

            Assert.That(response.Status, Is.EqualTo(200));
        }

        [TearDown]
        public async Task TearDown()
        {
            await _request.DisposeAsync();
            _playwright.Dispose();
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            _apiFixture.Dispose();
        }
    }
}