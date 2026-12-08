using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RainbowMage.OverlayPlugin
{
    public class GameRepoInfo
    {
        //CN 7.59
        public static readonly Version version = new Version(7, 5);
        public static readonly int ActorMoveOpcode = 0x03C2;
        public static readonly int ActorSetPosOpcode = 0x03AB;
        public static readonly int BattleTalk2Opcode = 0x034F;
        public static readonly int CEDirectorOpcode = 0x0304;
        public static readonly int CountdownOpcode = 0x0264;
        public static readonly int CountdownCancelOpcode = 0x03D5;
        public static readonly int MapEffectOpcode = 0x014E;
        public static readonly int NpcYellOpcode = 0x00B9;
        public static readonly int RSVDataOpcode = 0x0168;
        public static readonly int MapEffect4Opcode = 0x00BB;
        public static readonly int MapEffect8Opcode = 0x03BB;
        public static readonly int MapEffect12Opcode = 0x030C;
    }
}
