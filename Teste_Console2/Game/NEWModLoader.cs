using Engine;
using Engine.Graphics;
using Game;
using GameEntitySystem;
using TemplatesDatabase;

namespace Teste_Console2.Game
{
    public class NEWModLoader : ModLoader
    {
        public NewComponentHumanModel m_newComponentHumanModel;
        public ButtonWidget m_emotButtonWidget;

        // Inicialização do mod
        public override void __ModInitialize()
        {
           


            // Registrar hook da GUI
            ModsManager.RegisterHook("GuiUpdate", this);

            base.__ModInitialize(); // chama o método padrão da base
        }



        // Atualização da GUI
        public override void GuiUpdate(ComponentGui componentGui)
        {
            try
            {
                // Obter componente humano com segurança
                if (componentGui.Entity != null)
                    m_newComponentHumanModel = componentGui.Entity.FindComponent<NewComponentHumanModel>();

                // Obter player e GUI com segurança
                if (componentGui.m_componentPlayer != null)
                {
                    ContainerWidget guiWidget = componentGui.m_componentPlayer.GuiWidget;
                    if (guiWidget != null)
                    {
                        m_emotButtonWidget = guiWidget.Children.Find<ButtonWidget>("EmotButton");

                        if (m_emotButtonWidget != null && m_emotButtonWidget.IsClicked)
                        {
                            EmojiWidget emojiWidget = new EmojiWidget(componentGui.m_componentPlayer);
                            componentGui.ModalPanelWidget = emojiWidget;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex);
            }

            base.GuiUpdate(componentGui);
        }

    }
}