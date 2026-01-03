using Engine;
using GameEntitySystem;
using System.Xml.Linq;
using TemplatesDatabase;

namespace Game
{
    public class EmojiWidget : CanvasWidget
    {
        public ButtonWidget m_emoji_Wave_ButtonButton;

        public ButtonWidget m_emoji_Applause_ButtonButton;

        public ButtonWidget m_emoji_Celebration_ButtonButton;

        public ButtonWidget m_emoji_ToPoint_ButtonButton;

        public ComponentPlayer m_componentPlayer;

        public NewComponentHumanModel m_newComponentHumanModel;

        public ComponentGui m_componentNewGui;


        public EmojiWidget(ComponentPlayer componentPlayer)
        {
            m_componentPlayer = componentPlayer;
          
            XElement node = ContentManager.Get<XElement>("Widgets/EmojiWidget");
            LoadContents(this, node);
            m_emoji_Wave_ButtonButton = Children.Find<ButtonWidget>("Emoji_Wave_ButtonButton");
            m_emoji_Applause_ButtonButton = Children.Find<ButtonWidget>("Emoji_Applause_ButtonButton");
            m_emoji_Celebration_ButtonButton = Children.Find<ButtonWidget>("Emoji_Celebration_ButtonButton");
            m_emoji_ToPoint_ButtonButton = Children.Find<ButtonWidget>("Emoji_ToPoint_ButtonButton");


        }


        public override void Update()
        {
            if (m_newComponentHumanModel == null)
            {
                SubsystemPlayers players =
                    GameManager.Project.FindSubsystem<SubsystemPlayers>(true);

                PlayerData playerData = players.PlayersData.FirstOrDefault();
                if (playerData?.ComponentPlayer == null)
                    return;
                m_componentNewGui = playerData.ComponentPlayer.ComponentGui.Entity.FindComponent<ComponentGui>(true);
                m_newComponentHumanModel = playerData.ComponentPlayer.Entity.FindComponent<NewComponentHumanModel>(true);
            }


            if (m_emoji_Wave_ButtonButton.IsClicked && m_componentPlayer != null)
            {
                var model =
                    m_componentPlayer.Entity
                        .FindComponent<NewComponentHumanModel>(true);

                model?.PlayWave();

                if (IsEmojiVisible())
                { 
                m_componentNewGui.ModalPanelWidget = null;
                }
            }

            if (m_emoji_Applause_ButtonButton.IsClicked && m_componentPlayer != null)
            {
                var model =
                    m_componentPlayer.Entity
                        .FindComponent<NewComponentHumanModel>(true);

                model?.PlayAPRAUDIR();

                if (IsEmojiVisible())
                {
                    m_componentNewGui.ModalPanelWidget = null;
                }
            }

            if (m_emoji_Celebration_ButtonButton.IsClicked && m_componentPlayer != null)
            {
                var model =
                    m_componentPlayer.Entity
                        .FindComponent<NewComponentHumanModel>(true);

                model?.PlayCelebration();

                if (IsEmojiVisible())
                {
                    m_componentNewGui.ModalPanelWidget = null;
                }
            }

            if (m_emoji_ToPoint_ButtonButton.IsClicked && m_componentPlayer != null)
            {
                var model =
                    m_componentPlayer.Entity
                        .FindComponent<NewComponentHumanModel>(true);

                model?.PlayToPoint();

                if (IsEmojiVisible())
                {
                    m_componentNewGui.ModalPanelWidget = null;
                }
            }


        }
        public virtual bool IsEmojiVisible() => m_componentNewGui.ModalPanelWidget is EmojiWidget;


    }
}