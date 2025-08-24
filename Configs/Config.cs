using Exiled.API.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StaminaOnJump.Configs
{
    public class Config : IConfig
    {
        [Description("Is the plugin enabled?")]
        public bool IsEnabled { get; set; } = true;
        [Description("Debug mode")]
        public bool Debug { get; set; } = false;
        [Description("Amount of stamina to reduce when a player jumps.")]
        public float StaminawhenPlayerJump { get; set; } = 0.25f;
        [Description("Amount of stamina to reduce when a player jumps with Anti-207 effect.")]
        public float StaminawhenPlayerJumpwithAnti207 { get; set; } = 0.50f;
        [Description("Duration of the broadcast message when a player jumps.")]
        public ushort BroadcastMessageDuration { get; set; } = 2;
    }
}
