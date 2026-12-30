using System.Windows;
using System.Windows.Controls;

namespace ConfigApp.Tabs.Voting
{
    public class AltstreamTab : Tab
    {
        private CheckBox? m_EnableAltstreamVoting = null;
        private TextBox? m_ChannelName = null;
        private PasswordBox? m_BotToken = null;

        private void SetElementsEnabled(bool state)
        {
            if (m_ChannelName is not null)
                m_ChannelName.IsEnabled = state;
            if (m_BotToken is not null)
                m_BotToken.IsEnabled = state;
        }

        protected override void InitContent()
        {
            PushNewColumn(new GridLength(340f));
            PushNewColumn(new GridLength(10f));
            PushNewColumn(new GridLength(150f));
            PushNewColumn(new GridLength(250f));
            PushNewColumn(new GridLength(10f));
            PushNewColumn(new GridLength());

            PushRowEmpty();
            PushRowEmpty();
            PushRowEmpty();
            m_EnableAltstreamVoting = new CheckBox()
            {
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center,
                Content = "Enable Altstream Voting"
            };
            m_EnableAltstreamVoting.Click += (sender, eventArgs) =>
            {
                SetElementsEnabled(m_EnableAltstreamVoting.IsChecked.GetValueOrDefault());
            };
            PushRowElement(m_EnableAltstreamVoting);
            PopRow();

            PushRowSpacedPair("Channel Name", m_ChannelName = new TextBox()
            {
                Width = 120f,
                Height = 20f
            });
            PopRow();

            PushRowSpacedPair("Bot Token", m_BotToken = new PasswordBox()
            {
                Width = 120f,
                Height = 20f
            });

            SetElementsEnabled(false);
        }

        public override void OnLoadValues()
        {
            if (m_EnableAltstreamVoting is not null)
            {
                m_EnableAltstreamVoting.IsChecked = OptionsManager.VotingFile.ReadValue("EnableVotingAltstream", false);
                SetElementsEnabled(m_EnableAltstreamVoting.IsChecked.GetValueOrDefault());
            }
            if (m_ChannelName is not null)
                m_ChannelName.Text = OptionsManager.VotingFile.ReadValue<string>("AltstreamChannelName");
            if (m_BotToken is not null)
                m_BotToken.Password = OptionsManager.VotingFile.ReadValue<string>("AltstreamBotToken");
        }

        public override void OnSaveValues()
        {
            OptionsManager.VotingFile.WriteValue("EnableVotingAltstream", m_EnableAltstreamVoting?.IsChecked);
            OptionsManager.VotingFile.WriteValue("AltstreamChannelName", m_ChannelName?.Text);
            OptionsManager.VotingFile.WriteValue("AltstreamBotToken", m_BotToken?.Password);
        }
    }
}
