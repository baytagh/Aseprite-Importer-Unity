using UnityEngine;

namespace SpriteLib {
    /// <summary>
    /// 单个image内的vector数据
    /// </summary>
    public class SpriteVectorData {
        private SpriteImage _img;
        public Vector3[] Apoint; // 点数
        private const int TYPE_LUSTER = 0;
        private const int TYPE_VECTOR = 2;
        private const int TYPE_LUSTER_HAS_VECTOR = 8;
        private int _type;

        #region ctor

        public SpriteVectorData(SpriteImage img) {
            _img = img;
        }

        #endregion

        public bool IsLusterLayerMask() => _type == TYPE_LUSTER_HAS_VECTOR;
        
        /// <summary>
        /// 根据vector数据创建collider
        /// </summary>
        /// <param name="coll"></param>
        /// <param name="ppu"></param>
        public void MakeCollider(PolygonCollider2D coll, float ppu) {
            if (Apoint == null) {
                coll.pathCount = 0;
            }
            else {
                int path_count = 1;
                int len = Apoint.Length;
                // 遍历所有的点
                for (int i = 1; i < len; i++) {
                    if (((int)Apoint[i].z & 1) != 0) { // 判定为路径头，路径++
                        ++path_count;
                    }
                }

                coll.pathCount = path_count; // 设定pathcount
                int path_begin_i = 0; // 单条路径的起始index
                int path_i = 0; // 路径index
                for (int i = 1; i < len; i++) {
                    if (i == len || ((int)Apoint[i].z & 1) != 0) { // 判定末尾或者路径头
                        Vector2[] path = new Vector2[i - path_begin_i]; // 单条路径
                        for (int index = path_begin_i; index < i; index++) { // 向路径添加点
                            Vector2 vec = Apoint[index] / ppu;
                            vec.y *= -1f;
                            Apoint[index - path_begin_i] = vec;
                        }
                        
                        coll.SetPath(path_i, path);
                        path_begin_i = i;
                    }
                }
            }
        }
    }
}