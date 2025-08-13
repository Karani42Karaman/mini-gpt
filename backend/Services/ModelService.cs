using MiniChatGPT.Models;

namespace MiniChatGPT.Services
{
    public class ModelService
    {
        private readonly List<AvailableModel> _availableModels;

        public ModelService()
        {
            _availableModels = new List<AvailableModel>
            {
                new AvailableModel 
                { 
                    Name = "llama3", 
                    DisplayName = "Llama 3", 
                    Description = "Meta'nın Llama 3 modeli - genel amaçlı AI",
                    IsImageModel = false
                },
                new AvailableModel 
                { 
                    Name = "llava", 
                    DisplayName = "LLaVA", 
                    Description = "Görsel anlama ve analiz için LLaVA modeli",
                    IsImageModel = true
                },
                new AvailableModel 
                { 
                    Name = "mistral", 
                    DisplayName = "Mistral", 
                    Description = "Mistral AI'nın hızlı ve verimli modeli",
                    IsImageModel = false
                },
                new AvailableModel 
                { 
                    Name = "codellama", 
                    DisplayName = "Code Llama", 
                    Description = "Kod yazma ve analiz için özel model",
                    IsImageModel = false
                }
            };
        }

        public List<AvailableModel> GetAvailableModels()
        {
            return _availableModels;
        }

        public AvailableModel? GetModelByName(string name)
        {
            return _availableModels.FirstOrDefault(m => m.Name == name);
        }

        public void AddModel(AvailableModel model)
        {
            if (!_availableModels.Any(m => m.Name == model.Name))
            {
                _availableModels.Add(model);
            }
        }

        public void RemoveModel(string name)
        {
            var model = _availableModels.FirstOrDefault(m => m.Name == name);
            if (model != null)
            {
                _availableModels.Remove(model);
            }
        }
    }
}
