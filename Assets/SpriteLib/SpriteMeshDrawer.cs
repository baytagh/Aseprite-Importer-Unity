using System;
using AtlasPacker;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SpriteLib {
    /// <summary>
    /// sprite的绘制
    /// </summary>
    public class SpriteMeshDrawer : MeshDrawer {
        public SpriteFrame src_frm; // 当前的frame
        private float _offset_xpx; // 偏移offset xpx
        private float _offset_ypx;

        public static bool do_not_draw_hidden_layer = false;

        /// <summary>
        /// 三角形的正向连接
        /// </summary>
        public static readonly int[] Asimple_rect_tri = {
            0, 1, 2, 0, 2, 3
        };

        /// <summary>
        /// 三角形的反向连接
        /// </summary>
        public static readonly int[] Asimple_rect_tri_flipped = {
            0, 2, 1, 0, 3, 2
        };

        private Mesh _mesh; // 网格
        private bool _mesh_cloned; // 当前mesh是否为cloned
        private bool _use_buf_triangle; // 是否使用三角形的buf
        private static int[] _Atri_buf = new int[30]; // 三角形配置的buffer

        #region 属性方法

        /// <summary>
        /// 主纹理
        /// </summary>
        public Texture Texture => src_frm.GetImageTexture();

        /// <summary>
        /// 图形的宽度
        /// </summary>
        public float Width => src_frm != null ? src_frm.SPose.width : SpriteCharaLoader.DEFAULT_PPU;
        
        /// <summary>
        /// 图形高度
        /// </summary>
        public float Height => src_frm != null ? src_frm.SPose.height : SpriteCharaLoader.DEFAULT_PPU;

        /// <summary>
        /// mesh的宽度
        /// </summary>
        public float MeshWidth =>
            (_Avertices[2].x - _Avertices[0].x) * (src_frm != null ? src_frm.SCharacter.ppu : SpriteCharaLoader.DEFAULT_PPU);

        /// <summary>
        /// mesh的高度
        /// </summary>
        public float MeshHeight =>
            (_Avertices[2].y - _Avertices[0].y) * (src_frm != null ? src_frm.SCharacter.ppu : SpriteCharaLoader.DEFAULT_PPU);

        /// <summary>
        /// 判定渲染缓存是否释放
        /// </summary>
        public bool CacheReleased => _Avertices == null;
        
        #endregion

        #region ctor

        /// <summary>
        /// 
        /// </summary>
        /// <param name="no_create_mesh">不要创建Mesh对象网格</param>
        public SpriteMeshDrawer(bool no_create_mesh = false) {
            // 当不需要创建网格时
            if (SpriteCharaLoader.no_create_mesh_in_aseprite || no_create_mesh) {
                return;
            }

            _mesh = new Mesh();
            _mesh_cloned = true;
        }

        #endregion

        #region 构建网格

        /// <summary>
        /// 根据frame构建网格
        /// </summary>
        /// <param name="frame"></param>
        /// <returns></returns>
        public Mesh MakeMesh(SpriteFrame frame) => MakeMesh(frame, _offset_xpx, _offset_ypx);

        /// <summary>
        /// 根据frame构建新的网格
        /// </summary>
        /// <param name="frame"></param>
        /// <param name="offset_pixel_x"></param>
        /// <param name="offset_pixel_y"></param>
        /// <returns></returns>
        public Mesh MakeMesh(SpriteFrame frame, float offset_pixel_x, float offset_pixel_y) {
            src_frm = frame;
            int layer_cnt = frame.CountLayers(); // frame的layer数量
            int alloc_ver = layer_cnt * 4; // 需要申请的顶点数量
            int alloc_tri = layer_cnt * 6; // 需要申请的三角形容量
            color.r = color.g = color.b = color.a = byte.MaxValue; // 设置颜色为初始化
            if (_Avertices == null || _Avertices.Length != alloc_ver) { // 配置定点数
                _Avertices = new Vector3[alloc_ver];
                _Amesh_uv = new Vector2[alloc_ver];
                _Acolor = new Color32[alloc_ver];
                if (!_use_buf_triangle) { // 不使用buf三角形配置时
                    _Atri = new int[alloc_tri]; // 构建单独的三角形配置
                }
            }

            // 使用三角形buf配置时
            if (_use_buf_triangle) {
                _Atri = _Atri_buf; // 当前meshdrawer的三角形配置设置为三角形cache
                if (_Atri.Length < alloc_tri) {
                    _Atri_buf = _Atri = new int[alloc_tri]; // 保证长度
                }
            }

            // =========================构建网格
            _cver = 0;
            _ctri = 0;
            int sourceImageW = 0;
            int sourceImageH = 0;
            for (int i = 0; i < layer_cnt; ++i) { // 遍历所有的layer层进行网格构建
                SpriteLayer layer = frame.GetLayer(i);
                if (i == 0) // 第一个layer
                    layer.Image.GetInputWH(ref sourceImageW, ref sourceImageH); // 获取image的宽高
                if (sourceImageW > 0) {
                    _rectuv = layer.Image.rectuv;
                    if (layer.alpha > 0.0) { // layer的alpha值大于0时才进行绘制
                        color.a = (byte)(layer.alpha * byte.MaxValue);
                        DrawRotateGraph(_rectuv, layer.x, layer.y, layer.cell_width, layer.cell_height, layer.scl_x,
                            layer.scl_y, layer.rotR, sourceImageW, sourceImageH);
                    }
                }
            }

            // 网格非null时输出网格数据到网格
            if (_mesh != null) {
                if (_cver != _Avertices.Length) {
                    Array.Resize(ref _Avertices, _cver);
                    Array.Resize(ref _Amesh_uv, _cver);
                    Array.Resize(ref _Acolor, _cver);
                }

                // 将网格数据输出到mesh网格
                if (_ctri != _Atri.Length && !_use_buf_triangle)
                    Array.Resize(ref _Atri, _ctri);
                _mesh.name = src_frm.ToString();
                _mesh.Clear();
                _mesh.vertices = _Avertices;
                _mesh.uv = _Amesh_uv;
                _mesh.colors32 = _Acolor;
                _mesh.triangles = _Atri;
            }

            // 进行offset
            if (offset_pixel_x != (double)_offset_xpx || offset_pixel_y != (double)_offset_ypx)
                Offset(offset_pixel_x, offset_pixel_y);
            else if (_mesh != null) {
                _mesh.RecalculateNormals();
                _mesh.RecalculateBounds();
            }

            return _mesh;
        }

        #endregion

        #region 矩形网格绘制

        /// <summary>
        /// 矩形网格构建
        /// </summary>
        /// <param name="rect_uv"></param>
        /// <param name="xpx"></param>
        /// <param name="ypx"></param>
        /// <param name="wpx"></param>
        /// <param name="hpx"></param>
        /// <param name="scale_x"></param>
        /// <param name="scale_y"></param>
        /// <param name="rotR"></param>
        /// <param name="source_image_w"></param>
        /// <param name="source_image_h"></param>
        /// <returns></returns>
        private SpriteMeshDrawer DrawRotateGraph(Rect rect_uv, float xpx, float ypx, float wpx = -1f, float hpx = -1f,
            float scale_x = 1f, float scale_y = 1f, float rotR = 0f, int source_image_w = 0, int source_image_h = 0) {
            Matrix4x4 identity = Matrix4x4.identity;
            wpx = wpx <= 0f ? Helper.IntR(source_image_w * rect_uv.width) : wpx; // 图片的宽度像素
            hpx = hpx <= 0f ? Helper.IntR(source_image_h * rect_uv.height) : hpx; // 图片的高度像素
            if (scale_x == 1f && scale_y == 1f && rotR == 0f) {
                return RectLB(rect_uv, xpx - wpx * 0.5f, ypx - hpx * 0.5f, wpx, hpx, identity);
            }

            float ppu = src_frm.SCharacter.ppu;
            Matrix4x4 transformMat = Matrix4x4.Scale(new Vector3(scale_x, scale_y, 1f));
            if (rotR != 0f) {
                transformMat = Matrix4x4.Rotate(Quaternion.Euler(0f, 0f, rotR / (Helper.PI * 180f))) * transformMat;
            }

            transformMat = Matrix4x4.Translate(new Vector3(xpx / ppu, ypx / ppu)) * transformMat;
            return RectLB(rect_uv, -wpx * 0.5f, -hpx * 0.5f, wpx, hpx, transformMat, flipped: scale_x * scale_y < 0f);
        }

        /// <summary>
        /// 矩形网格构建
        /// </summary>
        /// <param name="rectuv"></param>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <param name="w"></param>
        /// <param name="h"></param>
        /// <param name="transform_mat"></param>
        /// <param name="divide_ppu_or_onPixel"></param>
        /// <param name="flipped"></param>
        /// <returns></returns>
        public SpriteMeshDrawer RectLB(Rect rectuv, float x, float y, float w, float h, Matrix4x4 transform_mat,
            bool divide_ppu_or_onPixel = true, bool flipped = false) {
            if (divide_ppu_or_onPixel) {
                float ppur = 1f / src_frm.SCharacter.ppu;
                x *= ppur;
                y *= ppur;
                w *= ppur;
                h *= ppur;
            }

            if (flipped) {
                Tri(0, 2, 1).Tri(0, 3, 2);
            }
            else {
                Tri(0, 1, 2).Tri(0, 2, 3);
            }

            float bottom = y + h;
            float right = x + w;
            Ver(x, y, new Vector2(rectuv.x, rectuv.y), transform_mat);
            Ver(x, bottom, new Vector2(rectuv.x, rectuv.yMax), transform_mat);
            Ver(right, bottom, new Vector2(rectuv.xMax, rectuv.yMax), transform_mat);
            Ver(right, y, new Vector2(rectuv.xMax, rectuv.y), transform_mat);
            return this;
        }

        #endregion

        /// <summary>
        /// 初始化为使用三角形cache
        /// </summary>
        /// <returns></returns>
        public SpriteMeshDrawer PrepareForTriCache() {
            _use_buf_triangle = true;
            _mesh = null; // 不使用网格
            return this;
        }

        /// <summary>
        /// 获取或者重上传网格数据构建mesh
        /// </summary>
        /// <param name="recreate">是否重构网格数据</param>
        /// <returns></returns>
        public Mesh GetMesh(bool recreate = false) {
            if (recreate) { // 需要重新构建网格时
                if (_mesh == null) {
                    _mesh = new Mesh();
                    _mesh_cloned = true;
                    _mesh.MarkDynamic();
                }

                if (src_frm != null) {
                    _mesh.name = src_frm.ToString();
                }

                // 上传网格数据到网格
                _mesh.vertices = _Avertices;
                _mesh.uv = _Amesh_uv;
                _mesh.colors32 = _Acolor;
                _mesh.triangles = _Atri;
            }

            return _mesh;
        }

        #region 顶点管理

        /// <summary>
        /// 偏移网格，对所有顶点进行操作
        /// </summary>
        /// <param name="shift_xpx"></param>
        /// <param name="shift_ypx"></param>
        /// <returns></returns>
        public SpriteMeshDrawer Offset(float shift_xpx, float shift_ypx) {
            if (_offset_xpx == shift_xpx && _offset_ypx == shift_ypx) {
                return this;
            }

            // 将每个顶点进行offset
            float ppu = src_frm.SCharacter.ppu;
            Vector3 offset = new Vector3((shift_xpx - _offset_xpx) / ppu, (shift_ypx - _offset_ypx) / ppu, 0f);
            _offset_xpx = shift_xpx;
            _offset_ypx = shift_ypx;
            for (int i = 0; i < _cver; i++) {
                _Avertices[i] += offset;
            }

            // ===================处理mesh的bounds
            if (_mesh != null) {
                _mesh.vertices = _Avertices;
                Bounds bounds = _mesh.bounds;
                bounds.center += offset;
                _mesh.bounds = bounds;
            }

            return this;
        }

        #endregion

        /// <summary>
        /// 释放网格缓存
        /// </summary>
        /// <returns></returns>
        public SpriteMeshDrawer ReleaseCache() {
            if (_mesh == null) {
                GetMesh(true); // 初始网格
            }
            // 释放所有缓存
            _Amesh_uv = null;
            _Avertices = null;
            _Acolor = null;
            _Atri = null;
            return this;
        }

        /// <summary>
        /// destroy时的方法
        /// </summary>
        public void Destruct() {
            // 释放所哟网格内容
            src_frm = null;
            _Amesh_uv = null;
            _Avertices = null;
            _Acolor = null;
            _Atri = null;
            if (_mesh_cloned) {
                Object.DestroyImmediate(_mesh);
                _mesh_cloned = false;
            }
            _mesh = null;
        }

        /// <summary>
        /// 配置三角形配置
        /// </summary>
        /// <returns></returns>
        public SpriteMeshDrawer FinalizeForTriCache() {
            _use_buf_triangle = false; // 设置不再使用buffer三角形配置
            if (_Atri == _Atri_buf) { // 当当前的meshdrawer使用三角形配置数组buffer时
                if (_ctri == 6 &&
                    _Atri_buf[0] == Asimple_rect_tri[0] && 
                    _Atri_buf[1] == Asimple_rect_tri[1] &&
                    _Atri_buf[2] == Asimple_rect_tri[2] && 
                    _Atri_buf[3] == Asimple_rect_tri[3] &&
                    _Atri_buf[4] == Asimple_rect_tri[4] && 
                    _Atri_buf[5] == Asimple_rect_tri[5])
                    _Atri_buf = Asimple_rect_tri; // 直接设置为simple
                else if (_ctri == 6 &&
                         _Atri_buf[0] == Asimple_rect_tri_flipped[0] &&
                         _Atri_buf[1] == Asimple_rect_tri_flipped[1] &&
                         _Atri_buf[2] == Asimple_rect_tri_flipped[2] &&
                         _Atri_buf[3] == Asimple_rect_tri_flipped[3] &&
                         _Atri_buf[4] == Asimple_rect_tri_flipped[4] &&
                         _Atri_buf[5] == Asimple_rect_tri_flipped[5]) {
                    _Atri_buf = Asimple_rect_tri_flipped; // 直接设置为反向的三角形配置
                }
                else {
                    // 否则创建新的，并且从buffer复制
                    _Atri = new int[_ctri];
                    Array.Copy(_Atri_buf, _Atri, _ctri);
                }
            }

            // fine顶点数
            if (_cver != _Avertices.Length) {
                Array.Resize(ref _Avertices, _cver);
                Array.Resize(ref _Amesh_uv, _cver);
                if (_Acolor != null) {
                    Array.Resize(ref _Avertices, _cver);
                }
            }

            return this;
        }

        #region 网格数据相关

        /// <summary>
        /// 将rect网格切分，分为m行n列
        /// </summary>
        /// <param name="n"></param>
        /// <param name="m"></param>
        /// <param name="target"></param>
        /// <param name="fnYLevelOverride"></param>
        /// <returns></returns>
        public SpriteMeshDrawer SliceRectMesh(int n, int m, SpriteMeshDrawer target = null,
            Func<float, float, float> fnYLevelOverride = null) {
            n = Helper.Max(1, n);
            m = Helper.Max(1, m);
            Vector2[] Auv;
            Color32[] Acolor;
            Vector3[] Avertices;
            GetRawVerAndTri(out Auv, out Acolor, out Avertices, out int[] _, out int _, out int _);
            Vector3 step_verx = (Avertices[3] - Avertices[0]) / n;
            Vector3 step_very = (Avertices[1] - Avertices[1]) / m;
            Vector2 step_uvx = (Auv[3] - Auv[0]) / n;
            Vector2 step_uvy = (Auv[1] - Auv[0]) / n;

            int length = (n + 1) * (m + 1);
            int[] new_triangles = new int[n * m * 6];
            Vector3[] new_vertices = new Vector3[length];
            Vector2[] new_uv = new Vector2[length];

            Vector3 ver = Avertices[0];
            Vector2 uv = Auv[0];

            // =======================切分顶点
            int num1 = 0;
            int num2 = 0;
            for (int index = 0; index < length; ++index) {
                new_vertices[index] = ver;
                new_uv[index] = uv;
                if (++num1 > n) {
                    num1 = 0;
                    ++num2;
                    float num3 = fnYLevelOverride != null ? fnYLevelOverride(num2, m) : num2;
                    ver = Avertices[0] + step_very * num3;
                    uv = Auv[0] + step_uvy * num3;
                }
                else {
                    ver += step_verx;
                    uv += step_uvx;
                }
            }

            // ===================构建三角形
            int num4;
            int num5 = num4 = 0;
            int num6 = n + 1;
            int num7 = 0;
            for (int index1 = 0; index1 < m; ++index1) {
                int num8 = num6 * index1;
                int num9 = num8 + num6;
                for (int index2 = 0; index2 < n; ++index2) {
                    int[] numArray1 = new_triangles;
                    int index3 = num7;
                    int num10 = index3 + 1;
                    int num11 = num8;
                    numArray1[index3] = num11;
                    int[] numArray2 = new_triangles;
                    int index4 = num10;
                    int num12 = index4 + 1;
                    int num13 = num9 + 1;
                    numArray2[index4] = num13;
                    int[] numArray3 = new_triangles;
                    int index5 = num12;
                    int num14 = index5 + 1;
                    int num15 = num8 + 1;
                    numArray3[index5] = num15;
                    int[] numArray4 = new_triangles;
                    int index6 = num14;
                    int num16 = index6 + 1;
                    int num17 = num8;
                    numArray4[index6] = num17;
                    int[] numArray5 = new_triangles;
                    int index7 = num16;
                    int num18 = index7 + 1;
                    int num19 = num9;
                    numArray5[index7] = num19;
                    int[] numArray6 = new_triangles;
                    int index8 = num18;
                    num7 = index8 + 1;
                    int num20 = num9 + 1;
                    numArray6[index8] = num20;
                    ++num8;
                    ++num9;
                }
            }
            
            target = target ?? this;
            target.SetRawVerAndTri(new_uv, Acolor, new_vertices, new_triangles);
            return target;
        }
        
        /// <summary>
        /// 合并顶点网格数据
        /// </summary>
        /// <param name="Ameshuv"></param>
        /// <param name="Acolor"></param>
        /// <param name="Avertices"></param>
        /// <param name="Atri"></param>
        /// <param name="cver"></param>
        /// <param name="ctri"></param>
        /// <returns></returns>
        public bool MergeRawVerAndTri(Vector2[] Ameshuv, Color32[] Acolor, Vector3[] Avertices, int[] Atri,
            int cver = -1, int ctri = -1) {
            cver = cver < 0 ? Avertices.Length : cver;
            ctri = ctri < 0 ? Atri.Length : ctri;
            if (_Amesh_uv == null)
                _Amesh_uv = Ameshuv;
            else if (Ameshuv != null)
                _Amesh_uv = Helper.Concat(_Amesh_uv, Ameshuv, _cver, cver);
            if (_Avertices == null)
                _Avertices = Avertices;
            else if (Avertices != null)
                _Avertices = Helper.Concat(_Avertices, Avertices, _cver, cver);
            if (_Acolor == null)
                _Acolor = Acolor;
            else if (Acolor != null)
                _Acolor = Helper.Concat(_Acolor, Acolor, _cver, cver);
            if (_Atri == null)
                _Atri = Atri;
            else if (Atri != null) {
                _Atri = Helper.Concat(_Atri, Atri, _ctri, ctri);
                int total_tri = _ctri + ctri;
                for (int tri_i = _ctri; tri_i < total_tri; ++tri_i)
                    _Atri[tri_i] += _cver;
            }

            _cver += cver;
            _ctri += ctri;
            if (_mesh != null)
                // 创建或者上传到网格
                GetMesh(true);
            return _mesh != null;
        }

        /// <summary>
        /// 获取网格数据
        /// </summary>
        /// <param name="Ameshuv"></param>
        /// <param name="Acolor"></param>
        /// <param name="Avertices"></param>
        /// <param name="Atri"></param>
        /// <param name="cver"></param>
        /// <param name="ctri"></param>
        /// <returns></returns>
        public bool GetRawVerAndTri(out Vector2[] Ameshuv, out Color32[] Acolor, out Vector3[] Avertices,
            out int[] Atri, out int cver, out int ctri) {
            Ameshuv = _Amesh_uv;
            Acolor = _Acolor;
            Avertices = _Avertices;
            Atri = _Atri;
            cver = _cver;
            ctri = _ctri;
            return Avertices != null;
        }

        /// <summary>
        /// 直接设置顶点网格数据
        /// </summary>
        /// <param name="Ameshuv"></param>
        /// <param name="Acolor"></param>
        /// <param name="Avertices"></param>
        /// <param name="Atri"></param>
        /// <param name="cver"></param>
        /// <param name="ctri"></param>
        /// <returns></returns>
        public bool SetRawVerAndTri(Vector2[] Ameshuv, Color32[] Acolor, Vector3[] Avertices, int[] Atri, int cver = -1,
            int ctri = -1) {
            _Amesh_uv = Ameshuv;
            _Acolor = Acolor;
            _Avertices = Avertices;
            _Atri = Atri;
            _cver = cver < 0 ? Ameshuv.Length : cver;
            _ctri = ctri < 0 ? Atri.Length : ctri;
            if (_mesh != null) {
                GetMesh(true);
            }

            return _mesh != null;
        }
        #endregion
    }
}