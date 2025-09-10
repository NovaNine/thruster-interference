using Sandbox.ModAPI;
using VRage.Game.Components;
using System.Collections.Generic;
using VRage.Game.ModAPI;
using VRage.ModAPI;
using System.Text;
using VRage.Utils;
using Sandbox.ModAPI.Interfaces.Terminal;
using VRageMath;

namespace NovaThrusterInterference
{
    [MySessionComponentDescriptor(MyUpdateOrder.AfterSimulation)]
    public class NovaThrusterInterferenceSession : MySessionComponentBase
    {
        private bool _started;
        private readonly HashSet<long> _subscribed = new HashSet<long>();

        public override void BeforeStart()
        {
            _started = true;
            // Hook terminal control getter so we can attach Info appender lazily to thrusters
            MyAPIGateway.TerminalControls.CustomControlGetter += OnCustomControlGetter;

            // Broadcast to all players via chat (server-side)
            if (MyAPIGateway.Multiplayer.IsServer)
            {
                try
                {
                    Sandbox.Game.MyVisualScriptLogicProvider.SendChatMessage("Nova Thruster Interference loaded", "NovaTI");
                }
                catch
                {
                    // Ignore: visual script provider may not be available very early
                }
            }
        }

        public override void UpdateAfterSimulation()
        {
            if (!_started || MyAPIGateway.Session == null)
                return;

            // Placeholder for future logic
        }

        protected override void UnloadData()
        {
            _started = false;
            MyAPIGateway.TerminalControls.CustomControlGetter -= OnCustomControlGetter;
            // Remaining handlers are cleaned up by OnBlockClosed when blocks close; nothing else required here.
        }

        private void OnCustomControlGetter(IMyTerminalBlock block, List<IMyTerminalControl> controls)
        {
            var thr = block as IMyThrust;
            if (thr == null)
                return;

            if (_subscribed.Add(block.EntityId))
            {
                block.AppendingCustomInfo += AppendThrusterInfo;
                block.OnClose += OnBlockClosed;
            }
        }

        private void OnBlockClosed(IMyEntity ent)
        {
            var block = ent as IMyTerminalBlock;
            if (block == null)
                return;

            if (_subscribed.Remove(block.EntityId))
            {
                block.AppendingCustomInfo -= AppendThrusterInfo;
                block.OnClose -= OnBlockClosed;
            }
        }

        private void AppendThrusterInfo(IMyTerminalBlock block, StringBuilder sb)
        {
            var thr = block as IMyThrust;
            if (thr == null)
                return;

            var grid = thr.CubeGrid as IMyCubeGrid;
            if (grid == null)
                return;

            System.UInt32 thrustDirectionMask = 0x000000;

            var slimBlocks = new List<IMySlimBlock>();
            grid.GetBlocks(slimBlocks, slim => slim.FatBlock is IMyThrust);

            foreach (var slim in slimBlocks)
            {
                var t = slim.FatBlock as IMyThrust;
                if (t == null)
                    continue;

                var dir = t.Orientation.Forward; // axis; ignoring +/- gives us the axis membership
                switch (dir)
                {
                  case Base6Directions.Direction.Left:
                    thrustDirectionMask |= 0x000001;
                    break;
                  case Base6Directions.Direction.Right:
                    thrustDirectionMask |= 0x000010;
                    break;
                  case Base6Directions.Direction.Up:
                    thrustDirectionMask |= 0x000100;
                    break;
                  case Base6Directions.Direction.Down:
                    thrustDirectionMask |= 0x001000;
                    break;
                  case Base6Directions.Direction.Forward:
                    thrustDirectionMask |= 0x010000;
                    break;
                  case Base6Directions.Direction.Backward:
                    thrustDirectionMask |= 0x100000;
                    break;
                }
            }

            int axes = Utils.CountBits((int)thrustDirectionMask);
            sb.AppendLine($"Thrust axes present (this grid): {axes}/6");
        }
    }
}
