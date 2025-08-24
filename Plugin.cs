using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using StaminaOnJump.Configs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StaminaOnJump
{
    public class Plugin : Plugin<Config, Translation>
    {
        public static Plugin Instance { get; private set; }
        public override string Name => "StaminaOnJump";
        public override string Author => "TigerII";
        public override string Prefix => "SoJ";
        public override Version Version => new Version(1, 0, 0);
        public override Version RequiredExiledVersion => new Version(9, 8, 1);
        public override void OnEnabled()
        {
            
            Instance = this;
            Exiled.Events.Handlers.Player.Jumping += OnJumping;
            base.OnEnabled();
            Log.Info($"plugin has been enabled at {DateTime.Now}.");
        }
        public override void OnDisabled()
        {
            Instance = null;
            Exiled.Events.Handlers.Player.Jumping -= OnJumping;
            base.OnDisabled();
        }
        public void OnJumping(JumpingEventArgs ev)
        {
            ev.Player.Broadcast(Plugin.Instance.Config.BroadcastMessageDuration, Plugin.Instance.Translation.PlayerJumpBroadcastMessage);
            if (ev.Player.IsScp)
                if (ev.Player.GetEffect(EffectType.Scp207))
                    ev.Player.Stamina -= 0f;
            if (ev.Player.GetEffect(EffectType.AntiScp207))
                ev.Player.Stamina -= Plugin.Instance.Config.StaminawhenPlayerJumpwithAnti207;
            ev.Player.Stamina -= Plugin.Instance.Config.StaminawhenPlayerJump;
            Log.Debug($"Player {ev.Player.Nickname} jumped.");

        }
    }
}
