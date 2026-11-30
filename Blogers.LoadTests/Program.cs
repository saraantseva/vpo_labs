using NBomber.CSharp;
using NBomber.Http.CSharp;
using NBomber.Contracts.Stats;

var httpClient = new HttpClient();
var apiUrl = "http://localhost:5000/api/blogers"; 

var baselineScenario = Scenario.Create("baseline", async context =>
{
    var request = Http.CreateRequest("GET", apiUrl);
    var response = await Http.Send(httpClient, request);
    return response;
})
.WithLoadSimulations(
    Simulation.IterationsForConstant(copies: 1, iterations: 10)
);

var loadScenario = Scenario.Create("load_test", async context =>
{
    var request = Http.CreateRequest("GET", apiUrl);
    var response = await Http.Send(httpClient, request);
    return response;
})
.WithLoadSimulations(
    Simulation.Inject(rate: 50, interval: TimeSpan.FromSeconds(1), during: TimeSpan.FromSeconds(30))
);

var stressScenario = Scenario.Create("stress_test", async context =>
{
    var request = Http.CreateRequest("GET", apiUrl);
    var response = await Http.Send(httpClient, request);
    return response;
})
.WithLoadSimulations(
    Simulation.RampingInject(rate: 10, interval: TimeSpan.FromSeconds(1), during: TimeSpan.FromSeconds(20)),
    Simulation.Inject(rate: 200, interval: TimeSpan.FromSeconds(1), during: TimeSpan.FromSeconds(10))
);

NBomberRunner
    .RegisterScenarios(baselineScenario, loadScenario, stressScenario)
    .WithReportFolder("load_reports")
    .WithReportFormats(ReportFormat.Html, ReportFormat.Csv)
    .Run();