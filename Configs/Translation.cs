using Exiled.API.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StaminaOnJump.Configs
{
    public class Translation : ITranslation
    {
        [Description("Message to broadcast when a player jumps. (delate to off message)")]
        public string PlayerJumpBroadcastMessage { get; set; } = "<color=yellow>You jumped! Stamina reduced.</color>";
    }
}
