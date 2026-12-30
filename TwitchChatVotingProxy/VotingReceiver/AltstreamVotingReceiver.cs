using AltStreamLib.Api;
using AltStreamLib.EventSub;
using AltStreamLib.EventSub.Chat.Models;
using Serilog;
using Shared;
using TwitchChatVotingProxy.ChaosPipe;

namespace TwitchChatVotingProxy.VotingReceiver
{
    /// <summary>
    /// Altstream voting receiver implementation
    /// </summary>
    class AltstreamVotingReceiver : IVotingReceiver
    {
        public static readonly int RECONNECT_INTERVAL = 1000;

        public event EventHandler<OnMessageArgs>? OnMessage = null;

        private readonly string? m_ChannelName = null;
        private readonly string? m_BotToken = null;

        private ApiClient? m_ApiClient = null;
        private EventSubClient? m_EventSubClient = null;
        private readonly ChaosPipeClient m_ChaosPipe;
        private readonly ILogger m_Logger = Log.Logger.ForContext<AltstreamVotingReceiver>();

        private bool m_IsReady = false;

        public AltstreamVotingReceiver(OptionsFile config, ChaosPipeClient chaosPipe)
        {
            m_ChannelName = config.ReadValue<string>("AltstreamChannelName");
            m_BotToken = config.ReadValue<string>("AltstreamBotToken");

            m_ChaosPipe = chaosPipe;
        }

        public async Task<bool> Init()
        {
            if (string.IsNullOrWhiteSpace(m_ChannelName))
            {
                m_Logger.Fatal("Altstream channel is not set!");
                m_ChaosPipe.SendErrorMessage("Altstream channel is not set. Please set one in the config utility.");

                return false;
            }
            if (string.IsNullOrWhiteSpace(m_BotToken))
            {
                m_Logger.Fatal("Altstreak bot token is not set!");
                m_ChaosPipe.SendErrorMessage("Altstream bot token is not set. Please set one in the config utility.");

                return false;
            }

            m_Logger.Information($"Trying to connect to Altstream channel \"{m_ChannelName}\"");

            //m_ApiClient = new ApiClient(m_BotToken);
            m_EventSubClient = new EventSubClient(m_ChannelName, m_BotToken);

            m_EventSubClient.OnConnected += OnConnected;
            m_EventSubClient.OnTimeout += OnError;
            m_EventSubClient.OnDisconnected += OnDisconnected;
            m_EventSubClient.OnMessageReceived += OnMessageReceived;
            m_EventSubClient.ConnectAsync();

            return true;
        }

        public Task SendMessage(string message)
        {
            if (m_ApiClient is null)
                return Task.FromResult(0);

            try
            {
                foreach (var msg in message.Split("\n"))
                    m_ApiClient.SendChatMessageAsync(m_ChannelName, msg);
            }
            catch (Exception e)
            {
                m_Logger.Error(e, $"Failed to send message \"{message}\" to Altstream channel \"{m_ChannelName}\"");
            }

            return Task.FromResult(0);
        }

        /// <summary>
        /// Called when the Altstream client connects (callback)
        /// </summary>
        private void OnConnected()
        {
            m_Logger.Information("Successfully connected to Altstream");
        }
        /// <summary>
        /// Called when the Altstream client errors (callback)
        /// </summary>
        private void OnError()
        {
            m_Logger.Error("Altstream client error, disconnecting");
            m_EventSubClient?.Dispose();
            m_EventSubClient = null;
        }
        /// <summary>
        /// Called when the Altstream client disconnects (callback)
        /// </summary>
        private void OnDisconnected()
        {
            m_Logger.Error("Altstream client disconnecting");
            m_EventSubClient?.Dispose();
            m_EventSubClient = null;
        }
        /// <summary>
        /// Called when the Altstream client receives a message
        /// </summary>
        private void OnMessageReceived(Data data)
        {
            var evnt = new OnMessageArgs
            {
                Message = data.Message.Text,
                ClientId = data.Author.Id,
                Username = data.Author.ChannelName.ToLower() // lower case the username to allow case-insensitive comparisons
            };
            OnMessage?.Invoke(this, evnt);
        }
    }
}
