using FinancialTrackerRazorWebApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Abstractions;
using Microsoft.Identity.Web;
using System.Buffers.Text;

namespace FinancialTrackerRazorWebApp.Pages
{
    [Authorize]
    [AuthorizeForScopes(ScopeKeySection = "DownstreamFinancialTrackerApi:Scopes")]
    public class IndexModel : PageModel
    {
        private readonly IDownstreamApi _downstreamApi;
        private readonly IConfiguration _configuration;

        public IndexModel(IDownstreamApi downstreamApi,IConfiguration configuration)
        {
            this._downstreamApi = downstreamApi;
            this._configuration = configuration;
        }
        public async Task OnGet()
        {
            string baseUrl = _configuration.GetValue<string>("DownstreamFinancialTrackerApi:BaseUrl") ?? "";
            string fromDate = "2026-12-26";
            string toDate = "2026-12-31";

            var allDebitsWithInRange = await _downstreamApi.GetForUserAsync<IEnumerable<GetAllDebitsModel>>("DownstreamFinancialTrackerApi",
                opts =>
                {

                    opts.RelativePath = $"debit/getalldebitswithinrange/{fromDate}/{toDate}";

                });

            Console.WriteLine($"Count of debits: {allDebitsWithInRange?.Count()}");
        }
    }
}
