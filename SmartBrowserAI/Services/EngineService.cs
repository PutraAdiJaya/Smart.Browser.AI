using SmartBrowserAI.Models;
using System.Net.Http;

namespace SmartBrowserAI.Services
{
    /// <summary>
    /// Service implementation for managing AI engines
    /// </summary>
    public class EngineService : IEngineService
    {
        private readonly List<AIEngine> _engines;

        public EngineService()
        {
            _engines = InitializeEngines();
        }

        public Task<List<AIEngine>> GetEnginesAsync()
        {
            return Task.FromResult(_engines.ToList());
        }

        public Task<AIEngine?> GetEngineByIdAsync(string id)
        {
            var engine = _engines.FirstOrDefault(e => e.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
            return Task.FromResult(engine);
        }

        public async Task<bool> TestEngineAccessibilityAsync(AIEngine engine)
        {
            try
            {
                using var client = new HttpClient();
                client.Timeout = TimeSpan.FromSeconds(5);

                var response = await client.GetAsync(engine.Url);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public Task<List<AIEngine>> GetEnginesByCategoryAsync(EngineCategory category)
        {
            var engines = _engines.Where(e => e.Category == category).ToList();
            return Task.FromResult(engines);
        }

        public Task<List<AIEngine>> SearchEnginesAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return Task.FromResult(_engines.ToList());

            var engines = _engines.Where(e =>
                e.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                e.Description.Contains(query, StringComparison.OrdinalIgnoreCase)
            ).ToList();

            return Task.FromResult(engines);
        }

        private List<AIEngine> InitializeEngines()
        {
            return new List<AIEngine>
            {
                // TOP 10 AI ENGINES (2024/2025) - Most Popular First
                new AIEngine
                {
                    Id = "chatgpt",
                    Name = "ChatGPT",
                    Description = "OpenAI's flagship conversational AI with GPT-4o",
                    Url = "https://chat.openai.com",
                    IconPath = "/Resources/Icons/chatgpt.png",
                    Category = EngineCategory.ConversationalAI,
                    Status = EngineStatus.Ready
                },
                new AIEngine
                {
                    Id = "claude",
                    Name = "Claude",
                    Description = "Anthropic's polite and contextual AI assistant",
                    Url = "https://claude.ai",
                    IconPath = "/Resources/Icons/claude.png",
                    Category = EngineCategory.ConversationalAI,
                    Status = EngineStatus.Ready
                },
                new AIEngine
                {
                    Id = "gemini",
                    Name = "Google Gemini",
                    Description = "Google's advanced multimodal AI model",
                    Url = "https://gemini.google.com",
                    IconPath = "/Resources/Icons/gemini.png",
                    Category = EngineCategory.ConversationalAI,
                    Status = EngineStatus.Ready
                },
                new AIEngine
                {
                    Id = "copilot",
                    Name = "Microsoft Copilot",
                    Description = "Microsoft's AI assistant integrated with Office 365",
                    Url = "https://copilot.microsoft.com",
                    IconPath = "/Resources/Icons/copilot.png",
                    Category = EngineCategory.ProductivityAssistant,
                    Status = EngineStatus.Ready
                },
                new AIEngine
                {
                    Id = "perplexity",
                    Name = "Perplexity",
                    Description = "AI search engine with sourced answers",
                    Url = "https://perplexity.ai",
                    IconPath = "/Resources/Icons/perplexity.png",
                    Category = EngineCategory.ConversationalSearch,
                    Status = EngineStatus.Ready
                },
                new AIEngine
                {
                    Id = "deepseek",
                    Name = "DeepSeek",
                    Description = "Research-focused AI for deep topic exploration",
                    Url = "https://chat.deepseek.com",
                    IconPath = "/Resources/Icons/deepseek.png",
                    Category = EngineCategory.ResearchLearning,
                    Status = EngineStatus.Ready
                },
                new AIEngine
                {
                    Id = "grok",
                    Name = "Grok",
                    Description = "xAI's conversational AI with real-time data",
                    Url = "https://grok.com",
                    IconPath = "/Resources/Icons/grok.png",
                    Category = EngineCategory.ConversationalAI,
                    Status = EngineStatus.Ready
                },
                new AIEngine
                {
                    Id = "pi",
                    Name = "Pi (Personal Intelligence)",
                    Description = "Inflection AI's personal assistant",
                    Url = "https://pi.ai",
                    IconPath = "/Resources/Icons/pi.png",
                    Category = EngineCategory.ConversationalAI,
                    Status = EngineStatus.Ready
                },
                new AIEngine
                {
                    Id = "poe",
                    Name = "Poe",
                    Description = "Multi-model AI platform by Quora",
                    Url = "https://poe.com",
                    IconPath = "/Resources/Icons/poe.png",
                    Category = EngineCategory.MultiModelChat,
                    Status = EngineStatus.Ready
                },
                new AIEngine
                {
                    Id = "intercom-fin",
                    Name = "Intercom Fin",
                    Description = "GPT-4 powered customer engagement AI",
                    Url = "https://www.intercom.com/fin",
                    IconPath = "/Resources/Icons/intercom.png",
                    Category = EngineCategory.ProductivityAssistant,
                    Status = EngineStatus.Ready
                },

                // Additional Popular AI Engines
                new AIEngine
                {
                    Id = "you",
                    Name = "You.com",
                    Description = "AI search and chat platform",
                    Url = "https://you.com",
                    IconPath = "/Resources/Icons/you.png",
                    Category = EngineCategory.ConversationalSearch,
                    Status = EngineStatus.Ready
                },
                new AIEngine
                {
                    Id = "character",
                    Name = "Character.AI",
                    Description = "AI character conversations and roleplay",
                    Url = "https://character.ai",
                    IconPath = "/Resources/Icons/character.png",
                    Category = EngineCategory.AIPersonalities,
                    Status = EngineStatus.Ready
                },
                new AIEngine
                {
                    Id = "replika",
                    Name = "Replika",
                    Description = "Personal AI companion",
                    Url = "https://replika.ai",
                    IconPath = "/Resources/Icons/replika.png",
                    Category = EngineCategory.AIPersonalities,
                    Status = EngineStatus.Ready
                },

                // Specialized AI Tools
                new AIEngine
                {
                    Id = "midjourney",
                    Name = "Midjourney",
                    Description = "AI image generation",
                    Url = "https://midjourney.com",
                    IconPath = "/Resources/Icons/midjourney.png",
                    Category = EngineCategory.AIArtGeneration,
                    Status = EngineStatus.Ready
                },
                new AIEngine
                {
                    Id = "dalle",
                    Name = "DALL-E",
                    Description = "OpenAI's image generator",
                    Url = "https://labs.openai.com",
                    IconPath = "/Resources/Icons/dalle.png",
                    Category = EngineCategory.AIArtGeneration,
                    Status = EngineStatus.Ready
                },
                new AIEngine
                {
                    Id = "stable-diffusion",
                    Name = "Stable Diffusion",
                    Description = "Open-source image generation",
                    Url = "https://stablediffusionweb.com",
                    IconPath = "/Resources/Icons/stable-diffusion.png",
                    Category = EngineCategory.AIArtGeneration,
                    Status = EngineStatus.Ready
                },
                new AIEngine
                {
                    Id = "runway",
                    Name = "RunwayML",
                    Description = "AI video and image tools",
                    Url = "https://runwayml.com",
                    IconPath = "/Resources/Icons/runway.png",
                    Category = EngineCategory.VideoEditing,
                    Status = EngineStatus.Ready
                },
                new AIEngine
                {
                    Id = "luma",
                    Name = "Luma Dream Machine",
                    Description = "AI video generation",
                    Url = "https://lumalabs.ai",
                    IconPath = "/Resources/Icons/luma.png",
                    Category = EngineCategory.VideoEditing,
                    Status = EngineStatus.Ready
                },
                new AIEngine
                {
                    Id = "elevenlabs",
                    Name = "ElevenLabs",
                    Description = "AI voice synthesis",
                    Url = "https://elevenlabs.io",
                    IconPath = "/Resources/Icons/elevenlabs.png",
                    Category = EngineCategory.VoiceGeneration,
                    Status = EngineStatus.Ready
                },
                new AIEngine
                {
                    Id = "murf",
                    Name = "Murf AI",
                    Description = "AI voiceover generator",
                    Url = "https://murf.ai",
                    IconPath = "/Resources/Icons/murf.png",
                    Category = EngineCategory.VoiceGeneration,
                    Status = EngineStatus.Ready
                },
                new AIEngine
                {
                    Id = "synthesia",
                    Name = "Synthesia",
                    Description = "AI video presenter",
                    Url = "https://synthesia.io",
                    IconPath = "/Resources/Icons/synthesia.png",
                    Category = EngineCategory.VideoEditing,
                    Status = EngineStatus.Ready
                },
                new AIEngine
                {
                    Id = "deepl",
                    Name = "DeepL",
                    Description = "AI translation service",
                    Url = "https://deepl.com",
                    IconPath = "/Resources/Icons/deepl.png",
                    Category = EngineCategory.TranslationWriting,
                    Status = EngineStatus.Ready
                },
                new AIEngine
                {
                    Id = "grammarly",
                    Name = "Grammarly",
                    Description = "AI writing assistant",
                    Url = "https://grammarly.com",
                    IconPath = "/Resources/Icons/grammarly.png",
                    Category = EngineCategory.WritingEnhancement,
                    Status = EngineStatus.Ready
                },

                // Coding & Development
                new AIEngine
                {
                    Id = "github-copilot",
                    Name = "GitHub Copilot",
                    Description = "AI-powered code assistant",
                    Url = "https://github.com/features/copilot",
                    IconPath = "/Resources/Icons/github-copilot.png",
                    Category = EngineCategory.ProductivityAssistant,
                    Status = EngineStatus.Ready
                },
                new AIEngine
                {
                    Id = "replit",
                    Name = "Replit",
                    Description = "AI-powered coding platform",
                    Url = "https://replit.com",
                    IconPath = "/Resources/Icons/replit.png",
                    Category = EngineCategory.ProductivityAssistant,
                    Status = EngineStatus.Ready
                },
                new AIEngine
                {
                    Id = "codet5",
                    Name = "CodeT5",
                    Description = "Code generation AI",
                    Url = "https://huggingface.co/Salesforce/codet5-large",
                    IconPath = "/Resources/Icons/codet5.png",
                    Category = EngineCategory.OpenSourceAI,
                    Status = EngineStatus.Ready
                },
                new AIEngine
                {
                    Id = "tabnine",
                    Name = "TabNine",
                    Description = "AI code completion",
                    Url = "https://tabnine.com",
                    IconPath = "/Resources/Icons/tabnine.png",
                    Category = EngineCategory.ProductivityAssistant,
                    Status = EngineStatus.Ready
                },
                new AIEngine
                {
                    Id = "codeium",
                    Name = "Codeium",
                    Description = "Free AI code assistant",
                    Url = "https://codeium.com",
                    IconPath = "/Resources/Icons/codeium.png",
                    Category = EngineCategory.ProductivityAssistant,
                    Status = EngineStatus.Ready
                },

                // Business & Productivity
                new AIEngine
                {
                    Id = "jasper",
                    Name = "Jasper",
                    Description = "AI content creation",
                    Url = "https://jasper.ai",
                    IconPath = "/Resources/Icons/jasper.png",
                    Category = EngineCategory.WritingEnhancement,
                    Status = EngineStatus.Ready
                },
                new AIEngine
                {
                    Id = "copy-ai",
                    Name = "Copy.ai",
                    Description = "AI copywriting tool",
                    Url = "https://copy.ai",
                    IconPath = "/Resources/Icons/copy-ai.png",
                    Category = EngineCategory.WritingEnhancement,
                    Status = EngineStatus.Ready
                },
                new AIEngine
                {
                    Id = "notion-ai",
                    Name = "Notion AI",
                    Description = "AI-powered workspace",
                    Url = "https://notion.so",
                    IconPath = "/Resources/Icons/notion.png",
                    Category = EngineCategory.ProductivityAssistant,
                    Status = EngineStatus.Ready
                },
                new AIEngine
                {
                    Id = "otter",
                    Name = "Otter.ai",
                    Description = "AI meeting transcription",
                    Url = "https://otter.ai",
                    IconPath = "/Resources/Icons/otter.png",
                    Category = EngineCategory.ProductivityAssistant,
                    Status = EngineStatus.Ready
                },
                new AIEngine
                {
                    Id = "tome",
                    Name = "Tome",
                    Description = "AI presentation maker",
                    Url = "https://tome.app",
                    IconPath = "/Resources/Icons/tome.png",
                    Category = EngineCategory.DesignCreativity,
                    Status = EngineStatus.Ready
                }
            };
        }
    }
}
