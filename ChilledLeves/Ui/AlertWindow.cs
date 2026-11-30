using ChilledLeves.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChilledLeves.Ui
{
    internal class AlertWindow : Window
    {
        public AlertWindow() : base(Loc.T("Notification Alert | Chilled Leves ###ChilledLevesNotifPopup"), ImGuiWindowFlags.AlwaysAutoResize)
        {
            P.windowSystem.AddWindow(this);
        }

        public void Dispose()
        {
            P.windowSystem.RemoveWindow(this);
        }

        public override void Draw()
        {
            ImGui.Text(Loc.T($"HEY! You've hit the threshold for the alert on this character for leves! \n") +
                       Loc.T($"This is just a nice little pop-up saying \" Hey, you should really turn these in before you cap out\""));
            ImGui.Dummy(new Vector2(0, 5));
            ImGui.Text(Loc.F("Current Leve Amount: {0} / 100", Utils.Allowances));
            if (ImGui.Button(Loc.T($"Hide Popup")))
            {
                SoundAlert.refreshOverlay = false;
                P.alertUi.IsOpen = false;
            }
        }
    }
}
