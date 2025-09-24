using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.ML;
using System.Globalization;
using System.Linq;
using Tradinggraph.Models;


namespace TradingGraph.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly IWebHostEnvironment _env;
        public List<string> Dates { get; set; } = new();
        public List<float> ActualPrices { get; set; } = new();
        public List<float> PredictedPrices { get; set; } = new();


        public IndexModel(ILogger<IndexModel> logger, IWebHostEnvironment env)
        {
            _logger = logger;
            _env = env;
        }

        public void OnGet()
        {
            var mlContext = new MLContext();
            var modelPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "models", "Model.zip");
            var dataPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "models", "Stockdata.csv");

            //var dataPath = Path.Combine(_env.ContentRootPath, "Stockdata.csv");

            var model = mlContext.Model.Load(modelPath, out var schema);
            var predictor = mlContext.Model.CreatePredictionEngine<StockData, StockPrediction>(model);
            var lines = System.IO.File.ReadAllLines(dataPath).Skip(1);
            foreach (var line in lines)
            {
                var parts = line.Split(',');
                if (parts.Length < 2) continue;

                var date = DateTime.Parse(parts[0], CultureInfo.InvariantCulture);
                var close = float.Parse(parts[1], CultureInfo.InvariantCulture);

                var prediction = predictor.Predict(new StockData { Close = close });

                Dates.Add(date.ToString("yyyy-MM-dd"));
                ActualPrices.Add(close);
                PredictedPrices.Add(prediction.PredictedClose);
            }


        }
    }
}
