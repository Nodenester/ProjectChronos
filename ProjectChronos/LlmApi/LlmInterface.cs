using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using LLama.Common;
using LLama;
using LLama.Abstractions;
using System.Xml;
using Newtonsoft.Json;
using ProjectChronos.Data;

namespace ProjectChronos.LlmApi
{
    public class LlmInterface
    {
        private string _modelPath;
        private ModelParams _modelParams;
        private LLamaWeights _model;
        private ConsoleManager _consoleManager;

        LLamaContext _context;
        InstructExecutor executor;


        public LlmInterface(string modelPath, ConsoleManager consoleManager)
        {
            _consoleManager = consoleManager;
            _modelPath = modelPath;
            InitializeModel();
        }

        private void InitializeModel()
        {
            _modelParams = new ModelParams(_modelPath)
            {
                ContextSize = 3096,
                GpuLayerCount = 45,
            };
            _model = LLamaWeights.LoadFromFile(_modelParams);
            _context = _model.CreateContext(_modelParams);
            executor = new InstructExecutor(_context);
        }

        public async Task ReloadModelAsync()
        {
            Console.Clear();

            if (_model != null)
            {
                _model.Dispose();
                _model = null;
            }
            if (_context != null)
            {
                _context.Dispose();
                _context = null;
            }
            InitializeModel();
            executor = new InstructExecutor(_context);
        }


        public async Task<string> ProcessTaskWithFunctionCall(string context, object functionMetadata, bool Reload = false)
        {
            if(Reload)
            {
                executor = new InstructExecutor(_context);
            }

            string response = "";
            string functionMetadataJson = JsonConvert.SerializeObject(functionMetadata, Newtonsoft.Json.Formatting.Indented);

            const string B_FUNC = "<FUNCTIONS>", E_FUNC = "</FUNCTIONS>\n\n";
            const string B_INST = "[INST] ", E_INST = " [/INST]";

            string formattedContext = $"{B_FUNC}{functionMetadataJson}{E_FUNC}{B_INST}{context}{E_INST}\n\n";
            var stopWords = new List<string> { "} }", ">", "}]}" };

            response = await ProcessTask(formattedContext, stopWords);
            response.Replace(">", "");

            return response;
        }

        public async Task<string> ProcessTask(string context, List<string> stopWords)
        {
            string response = "";
            // Consider saving the console state before starting to process.
            int previousMessageLine = Console.CursorTop; // Initial line before output starts.

            InferenceParams inferenceParams = new InferenceParams()
            {
                Temperature = 0.5f,
                MaxTokens = 2048,
                AntiPrompts = stopWords,
            };

            try
            {
                await foreach (var text in executor.InferAsync(context, inferenceParams))
                {
                    response += text;
                    _consoleManager.TokensGenerated++;
                }
            }
            catch
            {
                // Optional: Handle exceptions or errors if necessary
            }
            _consoleManager.TotalCalls++;
            return response;
        }
    }
}
