using System;
using System.Text;
using UnityEngine;

namespace SpriteLib {
    /// <summary>
    /// 为sprite专门封装的动画器
    /// </summary>
    [RequireComponent(typeof(MeshFilter))]
    [RequireComponent(typeof(MeshRenderer))]
    public class SpriteAnimator : BasicAnimator {
        private const string DEFAULT_SHADER = "Aseprite/Normal";

        private MeshFilter _target_meshF; // 目标meshfilter
        private MeshRenderer _target_meshR; // 目标渲染器
        public bool auto_switch_material = true;
        public string character_title; // character的title
        public string pose_title; // pose的title
        public AIM pose_aim; // pose的aim
        private float _offset_pixel_x; // 偏移量
        private float _offset_pixel_y;
        protected SpriteCharacter _scharacter;
        protected SpritePose _spose; // 当前的pose
        protected SpriteSequence _ssequence; // 当前的sequence
        protected Texture _texture; // 使用的texture
        protected Material[] _Amtr = new Material[1]; // 使用的mtr列表
        protected Material _mtr; // 主材质
        protected Color32 _color_for_material = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

        protected int _pre_loop_count; // 上一帧的循环数
        protected bool _is_character_loading; // character正在加载中的标志

        private int _pose_jump_flag = POSE_JUMP_ALLOW; // 允许自动跳转pose的flag
        private const int POSE_JUMP_ALLOW = 1; // 允许pose在动画结束后进行跳转
        private const int POSE_JUMP_IMMEDIATE = 2; // 动画在本帧进行强制跳转
        private const int POSE_JUMP_DENY = -1; // 不允许pose在动画结束后进行跳转
        private const int POSE_JUMP_IMMEDIATE_DENY = -2; // 不允许在当前帧进行强制跳转

        public Func<SpriteSequence, int, SpriteFrame> fld_fnReplaceCurrentFrame; // 用于更新frame的委托

        #region 属性方法

        /// <summary>
        /// 是否允许pose跳转
        /// </summary>
        public bool AllowPoseJump {
            get => _pose_jump_flag > 0;
            set {
                if (value) { // 允许跳转时
                    _pose_jump_flag = _pose_jump_flag < 0 ? POSE_JUMP_IMMEDIATE : POSE_JUMP_ALLOW;
                }
                else { // 禁用跳转时
                    _pose_jump_flag = _pose_jump_flag >= POSE_JUMP_IMMEDIATE ? POSE_JUMP_IMMEDIATE_DENY : 0;
                }
            }
        }

        /// <summary>
        /// 整体alpha
        /// </summary>
        public virtual float Alpha {
            get => _color_for_material.a / (float)byte.MaxValue;
            set {
                // 设置颜色的alpha值，并应用到渲染
                _color_for_material.a = (byte)Helper.Clamp(value * byte.MaxValue, 0, byte.MaxValue);
                if (_target_meshR == null || _mtr == null) {
                    return;
                }

                _mtr.SetColor("_Color", _color_for_material); // 设定材质的颜色
                _target_meshR.sharedMaterial = _mtr;
            }
        }

        /// <summary>
        /// 整体的color
        /// </summary>
        public virtual Color32 Color {
            get => _color_for_material;
            set {
                _color_for_material = value;
                if (_target_meshR == null || _mtr == null) {
                    return;
                }

                // 设置材质的颜色
                _mtr.SetColor("_Color", _color_for_material);
                _target_meshR.sharedMaterial = _mtr;
            }
        }

        /// <summary>
        /// 偏移xpx
        /// </summary>
        public float OffsetPixelX {
            get => _offset_pixel_x;
            set {
                if (_offset_pixel_x == value) {
                    return;
                }

                _offset_pixel_x = value;
                UpdateCurrentFrameMesh(true);
            }
        }

        /// <summary>
        /// 偏移ypx
        /// </summary>
        public float OffsetPixelY {
            get => _offset_pixel_y;
            set {
                if (_offset_pixel_y == value) {
                    return;
                }

                _offset_pixel_y = value;
                UpdateCurrentFrameMesh(true);
            }
        }

        #endregion

        /// <summary>
        /// 准备material
        /// </summary>
        /// <param name="mtr"></param>
        /// <param name="target_texture"></param>
        /// <returns></returns>
        public virtual Material PrepareMaterial(ref Material mtr, Texture target_texture) {
            if (mtr == null) {
                mtr = new Material(Shader.Find(DEFAULT_SHADER));
            }
            else {
                mtr.mainTexture = target_texture;
            }

            return mtr;
        }

        /// <summary>
        /// 设置mtr
        /// </summary>
        /// <param name="replace"></param>
        public virtual void SetRendererMaterial(Material replace) {
            _mtr = replace;
            _Amtr[0] = replace;
            _target_meshR.sharedMaterials = _Amtr;
        }

        /// <summary>
        /// 角色资源loading状态
        /// </summary>
        /// <returns></returns>
        public bool IsCharacterLoading() => _is_character_loading;
        
        /// <summary>
        /// 判定角色资源loading完成
        /// </summary>
        /// <returns></returns>
        public bool IsCharacterLoadFinished( )=> !_is_character_loading;
        
        /// <summary>
        /// 判断当前的pose
        /// </summary>
        /// <param name="title"></param>
        /// <param name="title2"></param>
        /// <param name="strict"></param>
        /// <returns></returns>
        public bool IsPose(string title, string title2, bool strict = false) {
            return IsPose(title, strict) || IsPose(title2, strict);
        }

        /// <summary>
        /// 判定当前pose
        /// </summary>
        /// <param name="title"></param>
        /// <param name="strict"></param>
        /// <returns></returns>
        public virtual bool IsPose(string title, bool strict = false) {
            return _spose != null && (_spose.title == title || !strict && _scharacter.GetPoseByName(title) == _spose);
        }

        /// <summary>
        /// 判断当前的pose
        /// </summary>
        /// <param name="stb"></param>
        /// <param name="strict"></param>
        /// <param name="char_index"></param>
        /// <param name="char_length"></param>
        /// <returns></returns>
        public bool IsPose(StringBuilder stb, bool strict = false, int char_index = 0, int char_length = -1) {
            if (char_length < 0) {
                char_length = stb.Length - char_index;
            }

            return _spose != null && (Helper.IsSame(stb, _spose.title, char_index, char_length) ||
                                      !strict && _scharacter.GetPoseByName(stb, char_index, char_length) == _spose);
        }

        /// <summary>
        /// 设置character
        /// </summary>
        /// <param name="title"></param>
        public void SetCharacter(string title) {
            character_title = title;
            _texture = null;
            SpriteCharacter pre = _scharacter;
            _scharacter = SpriteCharaLoader.GetCharacter(character_title);
            if (_scharacter == null || pre == _scharacter) {
                return;
            }

            if (!_scharacter.IsLoadCompleted()) {
                // 当当前的character正在加载中时
                _is_character_loading = true;
                _spose = null;
                _ssequence = null;
            }
            else {
                SetPose(pose_title, 1);
            }
        }

        /// <summary>
        /// 设置pose
        /// </summary>
        /// <param name="title"></param>
        /// <param name="restart_anim">-1，不进行restart，1 restart</param>
        public virtual void SetPose(string title, int restart_anim = -1) {
            if (title == pose_title && restart_anim <= 0) {
                return;
            }

            switch (title) { // 判定pose的title
                case "":
                    break;
                case null:
                    break;
                default:
                    pose_title = title; // 设定title
                    SpritePose pre = _spose; // 先前的pose
                    if (_scharacter == null || _is_character_loading) {
                        break;
                    }

                    SpritePose pose = _scharacter.GetPoseByName(title); // 获取新pose
                    if (pose == null) {
                        Debug.Log(gameObject.name + " SpriteAnimator所引用的pose: " + title + "不存在");
                        pose = _scharacter.GetPose(0); // 获取character的第一个pose
                    }

                    SetPoseAfter(pose, pre, restart_anim); // 设定pose
                    break;
            }
        }

        /// <summary>
        /// 设置pose
        /// </summary>
        /// <param name="pose"></param>
        /// <param name="restart_anim"></param>
        public void SetPose(SpritePose pose, int restart_anim = -1) {
            SpritePose pre_pose = _spose;
            if (pre_pose == null || pose == pre_pose && restart_anim <= 0) {
                return;
            }

            pose_title = pose.title;
            if (_scharacter != pose.schara) {
                _scharacter = pose.schara;
                character_title = _scharacter.title;
            }

            if (_scharacter == null || _scharacter.IsLoading()) {
                return;
            }

            SetPoseAfter(pose, pre_pose, restart_anim);
        }

        /// <summary>
        /// 内部的设置pose
        /// </summary>
        /// <param name="pose"></param>
        /// <param name="pre_pose">先前的pose</param>
        /// <param name="restart_anim"></param>
        private void SetPoseAfter(SpritePose pose, SpritePose pre_pose, int restart_anim = -1) {
            _spose = pose;
            if (auto_switch_material) {
                Texture image = _spose.GetSequence(0).GetFrame(0).GetImageTexture();
                if (_texture != image) {
                    _texture = image;
                    _Amtr[0] = PrepareMaterial(ref _mtr, _texture);
                    _mtr.mainTexture = _texture;
                    _target_meshR.sharedMaterials = _Amtr;
                }
            }

            if (restart_anim == -1000) {
                return;
            }

            if (restart_anim <= -1) {
                // 动画pose改变时
                restart_anim = pre_pose != pose ? 1 : 0;
            }

            if (_spose == null || _spose == pre_pose && restart_anim != 1) {
                return;
            }

            SetAim(pose_aim, restart_anim);
        }

        /// <summary>
        /// 设置aim
        /// </summary>
        /// <param name="aim"></param>
        /// <param name="restart_anim">1:reset动画, 0:不reset</param>
        public void SetAim(AIM aim, int restart_anim = -1) => SetAim((int)aim, restart_anim);
        
        /// <summary>
        /// 设置aim
        /// </summary>
        /// <param name="aim"></param>
        /// <param name="restart_anim">1:reset动画, 0:不reset</param>
        /// <returns></returns>
        public virtual bool SetAim(int aim, int restart_anim = -1) {
            pose_aim = (AIM)aim;
            SpriteSequence pre_sequence = _ssequence; // 保存先前的sequence
            bool flag = false;
            if (_spose != null && !_is_character_loading) {
                _ssequence = _spose.GetSequence(aim);
                if (restart_anim == -1) {
                    restart_anim = pre_sequence != _ssequence ? 1 : 0; // 当先前的sequence与现在的不一样时，允许restart_anim
                }

                if (_ssequence != null) {
                    if (_ssequence != pre_sequence) {
                        // 当改变了sequence时
                        _loop_to = _ssequence.loop_to;
                        _frame_count = _ssequence.CountFrames();
                        CalculateFrameDuration();
                        if (restart_anim == 1) {
                            // reset动画
                            AnimReset();
                        }
                        else {
                            // 当不需要reset动画时
                            int set_frame = Helper.Clamp(_iframe, 0, _frame_count - 1); // 保持当前的frameindex
                            if (set_frame != _iframe) {
                                // 动画帧改变时
                                AnimReset(set_frame); // 改变动画帧
                            }
                        }
                        
                        flag = true;
                    }
                    else if (restart_anim == 1) {
                        // reset动画
                        // 没有改变sequence且需要restart_anim时
                        AnimReset();
                    }
                }
                else if (restart_anim == 1) {
                    AnimReset();
                }

                // 处理pose jump相关
                if (restart_anim == 1) {
                    _pose_jump_flag = _pose_jump_flag >= POSE_JUMP_IMMEDIATE ? POSE_JUMP_ALLOW : 0;
                }

                _pre_loop_count = -1; // pre loop count重置
            }

            return flag || restart_anim >= 1;
        }

        /// <summary>
        /// 设置网格的offset偏移
        /// </summary>
        /// <param name="pixel_x"></param>
        /// <param name="pixel_y"></param>
        public void SetOffsetPixel(float pixel_x, float pixel_y) {
            _offset_pixel_x = pixel_x;
            _offset_pixel_y = pixel_y;
            UpdateCurrentFrameMesh(true);
        }

        /// <summary>
        /// 更新当前frame的网格
        /// </summary>
        /// <param name="force_rewrite_mesh"></param>
        /// <returns></returns>
        public virtual bool UpdateCurrentFrameMesh(bool force_rewrite_mesh = false) {
            if (_ssequence == null) {
                return false;
            }

            SpriteMeshDrawer smesh = _ssequence.GetFrame(_iframe).GetMeshDrawer(offset_pixel_x: _offset_pixel_x, offset_pixel_y: _offset_pixel_y);
            // 注释为先前版本，每个帧都会创建一个mesh，开销可能较大
            // Mesh mesh = _ssequence.GetFrame(_iframe).GetDrawMesh(offset_pixel_x: _offset_pixel_x, offset_pixel_y: _offset_pixel_y);
            // if (!force_rewrite_mesh || _target_meshF.sharedMesh == mesh) {
            if (!force_rewrite_mesh) { // 当强制重新写入网格时
                return false;
            }

            // _target_meshF.sharedMesh = mesh;
            Mesh mesh = _target_meshF.sharedMesh; // 获取原始网格

            if (mesh == null) {
                mesh = _target_meshF.sharedMesh = new Mesh();
                // 设置mesh为动态更新
                mesh.MarkDynamic();
                mesh.name = _scharacter.title; // 构建网格
            }

            // 输出网格数据到网格
            mesh.Clear(); // 清空并设置顶点等数据
            mesh.vertices = smesh.GetVerticesArray();
            mesh.uv = smesh.GetUvArray();
            mesh.colors32 = smesh.GetColorArray();
            mesh.triangles = smesh.GetTrangleArray();
            // 调用计算bounds和normal
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return true;
        }

        /// <summary>
        /// 获取当前在绘制的frame
        /// </summary>
        /// <returns></returns>
        public virtual SpriteFrame GetCurrentDrawnFrame() {
            if (fld_fnReplaceCurrentFrame != null) {
                return fld_fnReplaceCurrentFrame(_ssequence, _iframe);
            }

            return _ssequence == null ? null : _ssequence.GetFrame(_iframe);
        }

        /// <summary>
        /// 获取当前character
        /// </summary>
        /// <returns></returns>
        public SpriteCharacter GetCurrentCharacter() => _scharacter;

        /// <summary>
        /// 获取当前的pose
        /// </summary>
        /// <returns></returns>
        public SpritePose GetCurrentPose() => _spose;

        /// <summary>
        /// 获取当前的sequence
        /// </summary>
        /// <returns></returns>
        public SpriteSequence GetCurrentSequence() => _ssequence;

        /// <summary>
        /// 获取当前使用的texture
        /// </summary>
        /// <returns></returns>
        public Texture GetCurrentDrawnTexture() => _texture;

        /// <summary>
        /// 获取当前的material
        /// </summary>
        /// <returns></returns>
        public Material GetCurrentMaterial() => _mtr;

        #region unity event

        public virtual void Start() {
            if (_target_meshF == null) {
                _target_meshF = GetComponent<MeshFilter>();
            }

            if (_target_meshR == null) {
                _target_meshR = GetComponent<MeshRenderer>();
            }

            if (character_title == "" || _scharacter != null) {
                return;
            }

            SetCharacter(character_title); // 设定character
        }

        protected override void Update() {
            if (!CheckLoading(ref _is_character_loading) || _ssequence == null) {
                return;
            }
            base.Update(); // base更新
            if (_target_meshF == null || !IsChanged() && _loop_count == _pre_loop_count) { // 帧没有改变且loop次数也未改变时
                return;
            }

            if (_pose_jump_flag >= POSE_JUMP_IMMEDIATE || _pose_jump_flag > 0 && _loop_count >= _spose.end_jump_loop_count) {
                if (_pose_jump_flag <= 0) {
                    _pose_jump_flag = POSE_JUMP_IMMEDIATE_DENY;
                }
                else if (_spose.end_jump_title != null && _spose.end_jump_title != "") {
                // if (_spose.end_jump_title != null && _spose.end_jump_title != "") {
                    SetPose(_spose.end_jump_title, 1);
                    UpdateAnimator(0f); // 处理跳转前的第一帧
                }
            }
            
            // UpdateCurrentFrameMesh();
            UpdateCurrentFrameMesh(true);
            _pre_loop_count = _loop_count;
        }

        #endregion

        /// <summary>
        /// check character的loading状态
        /// </summary>
        /// <param name="is_chara_loading"></param>
        /// <returns></returns>
        public virtual bool CheckLoading(ref bool is_chara_loading) {
            if (is_chara_loading) {
                if (_scharacter == null || !_scharacter.IsLoadCompleted()) {
                    return false;
                }
                is_chara_loading = false;
                SetPose(pose_title, 1);
            }

            return true;
        }

        protected override float GetFrameDuration(int i) {
            return _ssequence == null ? 0f : _ssequence.GetFrame(i).duration / 1000f * Application.targetFrameRate;
        }

        protected override float GetFrameEndT(int i) {
            if (i < 0 || _ssequence == null) {
                return 0;
            }
            return i > _frame_count ? GetDuration() : _ssequence.GetFrame(i).end_ref60;
        }

        protected override void SetFrameDuration(int i, float t) {
            if (_ssequence == null) {
                return;
            }

            _ssequence.GetFrame(i).duration = t; // 设定指定frame的持续时间
        }

        protected override void SetFrameEndT(int i, float t) {
            if (_ssequence == null) {
                return;
            }

            _ssequence.GetFrame(i).end_ref60 = t; // 设定指定frame1的结束时间
        }

        /// <summary>
        /// 设定loading状态
        /// </summary>
        /// <param name="flag"></param>
        public void SetLoadingFlag(bool flag) => _is_character_loading = _is_character_loading || flag;
    }
}