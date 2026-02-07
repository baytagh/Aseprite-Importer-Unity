
namespace SpriteLib {
    /// <summary>
    /// sprite的组件信息
    /// </summary>
    public class SpritePartsInfo {
        public uint top_color = 0xff000000;
        public string name = ""; // 名称
        public string memo = "";
        public bool locked;

        public const int HLD_CLMS = 10;
        public const int HLD_ROWS = 2;
        private const uint SIMPLIFIED_RESOLUTION = 16;
        private const uint SIMPLIFIED_RESOLUTION_GREEN = 128;

        public void ReplaceToSimplifiedColor(int i) {
            ++i;
            uint num = (uint)(i % SIMPLIFIED_RESOLUTION);
            
        }
    }
}