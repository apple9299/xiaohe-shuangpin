using System;
using System.Drawing;
using System.Diagnostics;
using System.Windows.Forms;
using Microsoft.Win32;
using System.Runtime.InteropServices;

namespace XiaoheShuangpin
{
    internal static class Program
    {
        [DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();

        [STAThread]
        private static void Main()
        {
            try { SetProcessDPIAware(); }
            catch { }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }

    internal sealed class MainForm : Form
    {
        // 与微软拼音“双拼→自定义方案”的存储规则一致
        private const string KeyPath = @"Software\Microsoft\InputMethod\Settings\CHS";
        private const string SchemeName = "UserDefinedDoublePinyinScheme0";
        private const string SchemeData = "小鹤双拼*2*^*iuvdjhcwfg^xmlnpbksqszxkrltvyovt";
        private const string DpFlagName = "Enable Double Pinyin";

        private static readonly Color CText = Color.FromArgb(31, 35, 41);
        private static readonly Color CSub = Color.FromArgb(110, 116, 125);
        private static readonly Color COk = Color.FromArgb(0, 150, 95);
        private static readonly Color CWarn = Color.FromArgb(205, 125, 10);
        private static readonly Color CBad = Color.FromArgb(205, 55, 55);
        private static readonly Color CGray = Color.FromArgb(140, 145, 152);
        private static readonly Color CPrimary = Color.FromArgb(43, 108, 246);
        private static readonly Color CLine = Color.FromArgb(228, 230, 235);
        private static readonly Color CSoft = Color.FromArgb(244, 246, 248);

        private float _scale = 1f;
        private Label _lblKeyState;
        private Label _lblSchemeState;
        private Label _lblModeState;
        private TextBox _log;
        private CheckBox _chkEnableMode;

        public MainForm()
        {
            using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))
            {
                _scale = g.DpiX / 96f;
            }
            BuildUi();
            RefreshStatus();
            Log("工具已启动，当前用户：" + Environment.UserName);
            Log("目标位置：HKCU\\Software\\Microsoft\\InputMethod\\Settings\\CHS");
            Log("显示缩放：" + (int)(_scale * 100) + "%");
        }

        private int S(float v)
        {
            return (int)Math.Round(v * _scale);
        }

        private Font F(string family, float size, FontStyle style)
        {
            return new Font(family, size * _scale, style, GraphicsUnit.Point);
        }

        private void BuildUi()
        {
            Text = "小鹤双拼一键配置 · 微软拼音";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.White;
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(S(672), S(572));
            Font = F("Microsoft YaHei UI", 9F, FontStyle.Regular);

            Label title = new Label();
            title.Text = "小鹤双拼 · 一键配置";
            title.Font = F("Microsoft YaHei UI", 17F, FontStyle.Bold);
            title.ForeColor = CText;
            title.AutoSize = true;
            title.Location = new Point(S(24), S(18));
            Controls.Add(title);

            Label sub = new Label();
            sub.Text = "为「微软拼音」添加小鹤双拼方案，免安装、免管理员权限，双击即用";
            sub.ForeColor = CSub;
            sub.AutoSize = true;
            sub.Location = new Point(S(26), S(58));
            Controls.Add(sub);

            Panel card = new Panel();
            card.Location = new Point(S(24), S(88));
            card.Size = new Size(S(624), S(126));
            card.BackColor = Color.FromArgb(250, 251, 252);
            card.Paint += delegate(object s, PaintEventArgs e)
            {
                using (Pen p = new Pen(CLine))
                {
                    e.Graphics.DrawRectangle(p, 0, 0, card.Width - 1, card.Height - 1);
                }
            };
            Controls.Add(card);

            _lblKeyState = AddRow(card, 16, "输入法注册表项");
            _lblSchemeState = AddRow(card, 50, "小鹤双拼方案");
            _lblModeState = AddRow(card, 84, "双拼输入模式");

            _chkEnableMode = new CheckBox();
            _chkEnableMode.Text = "同时开启「双拼」输入模式（推荐）";
            _chkEnableMode.ForeColor = CText;
            _chkEnableMode.Font = F("Microsoft YaHei UI", 9F, FontStyle.Regular);
            _chkEnableMode.AutoSize = true;
            _chkEnableMode.Checked = true;
            _chkEnableMode.Location = new Point(S(26), S(224));
            Controls.Add(_chkEnableMode);

            Button btnApply = MakeButton("一键配置小鹤双拼", 24, 254, 220, CPrimary, Color.White, true);
            btnApply.Click += delegate { ApplyScheme(); };
            Controls.Add(btnApply);

            Button btnOpen = MakeButton("打开输入法设置", 258, 254, 182, CSoft, CText, false);
            btnOpen.Click += delegate { OpenSettings(); };
            Controls.Add(btnOpen);

            Button btnRemove = MakeButton("移除自定义方案", 454, 254, 194, CSoft, CText, false);
            btnRemove.Click += delegate { RemoveScheme(); };
            Controls.Add(btnRemove);

            Label logTitle = new Label();
            logTitle.Text = "运行日志";
            logTitle.ForeColor = CSub;
            logTitle.AutoSize = true;
            logTitle.Location = new Point(S(24), S(312));
            Controls.Add(logTitle);

            _log = new TextBox();
            _log.Multiline = true;
            _log.ReadOnly = true;
            _log.ScrollBars = ScrollBars.Vertical;
            _log.BackColor = Color.FromArgb(250, 251, 252);
            _log.ForeColor = Color.FromArgb(60, 66, 74);
            _log.BorderStyle = BorderStyle.FixedSingle;
            _log.Font = F("Consolas", 9F, FontStyle.Regular);
            _log.Location = new Point(S(24), S(332));
            _log.Size = new Size(S(624), S(150));
            Controls.Add(_log);

            Label hint = new Label();
            hint.Text = "配置后在「微软拼音 → 选项 → 双拼」里选中「小鹤双拼」。\r\n若列表未刷新，重开输入法设置页即可。";
            hint.ForeColor = CSub;
            hint.AutoSize = false;
            hint.Location = new Point(S(24), S(486));
            hint.Size = new Size(S(520), S(52));
            Controls.Add(hint);

            Button btnClose = MakeButton("退出", 560, 522, 88, CSoft, CText, false);
            btnClose.Click += delegate { Close(); };
            Controls.Add(btnClose);
        }

        private Label AddRow(Panel host, int top, string name)
        {
            Label l = new Label();
            l.Text = name;
            l.ForeColor = CSub;
            l.AutoSize = true;
            l.Location = new Point(S(20), S(top));
            host.Controls.Add(l);

            Label v = new Label();
            v.Text = "检测中…";
            v.ForeColor = CText;
            v.AutoSize = true;
            v.Font = F("Microsoft YaHei UI", 9F, FontStyle.Bold);
            v.Location = new Point(S(180), S(top));
            host.Controls.Add(v);
            return v;
        }

        private Button MakeButton(string text, int x, int y, int w, Color back, Color fore, bool primary)
        {
            Button b = new Button();
            b.Text = text;
            b.Location = new Point(S(x), S(y));
            b.Size = new Size(S(w), S(44));
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = primary ? 0 : 1;
            b.FlatAppearance.BorderColor = CLine;
            b.BackColor = back;
            b.ForeColor = fore;
            b.Font = F("Microsoft YaHei UI", 10F, primary ? FontStyle.Bold : FontStyle.Regular);
            b.Cursor = Cursors.Hand;
            return b;
        }

        private void SetState(Label l, string text, Color color)
        {
            l.Text = text;
            l.ForeColor = color;
        }

        private void RefreshStatus()
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(KeyPath, false))
            {
                if (key == null)
                {
                    SetState(_lblKeyState, "不存在（运行时会自动创建）", CWarn);
                }
                else
                {
                    SetState(_lblKeyState, "已就绪", COk);
                }

                string v = key == null ? null : key.GetValue(SchemeName) as string;
                if (v == null)
                {
                    SetState(_lblSchemeState, "未配置", CBad);
                }
                else if (v == SchemeData)
                {
                    SetState(_lblSchemeState, "已写入（内容与标准一致）", COk);
                }
                else
                {
                    SetState(_lblSchemeState, "已存在但内容不同", CWarn);
                }

                object flag = key == null ? null : key.GetValue(DpFlagName);
                int flagValue = -1;
                if (flag is int) flagValue = (int)flag;
                if (flagValue == 1)
                {
                    SetState(_lblModeState, "已开启", COk);
                }
                else if (flagValue == 0)
                {
                    SetState(_lblModeState, "已关闭", CWarn);
                }
                else
                {
                    SetState(_lblModeState, "未设置", CGray);
                }
            }
        }

        private void ApplyScheme()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(KeyPath))
                {
                    if (key == null)
                    {
                        Log("[失败] 无法打开或创建注册表项。");
                        MessageBox.Show(this, "无法写入注册表，请稍后重试。", "失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    key.SetValue(SchemeName, SchemeData, RegistryValueKind.String);
                    Log("[写入] " + SchemeName + " = " + SchemeData);

                    if (_chkEnableMode.Checked)
                    {
                        key.SetValue(DpFlagName, 1, RegistryValueKind.DWord);
                        Log("[写入] " + DpFlagName + " = 1");
                    }
                }

                string check = ReadScheme();
                RefreshStatus();

                if (check == SchemeData)
                {
                    Log("[校验] 通过，注册表内容正确。");
                    MessageBox.Show(this,
                        "配置完成！\r\n\r\n最后一步需要手动确认：\r\n设置 → 时间和语言 → 语言和区域 → 中文(简体)\r\n→ 语言选项 → 微软拼音 → 选项 → 双拼\r\n把「小鹤双拼」选中即可生效。",
                        "配置成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    Log("[校验] 未通过，实际值：" + (check == null ? "（空）" : check));
                    MessageBox.Show(this, "写入后校验未通过，请重试。", "校验失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                Log("[异常] " + ex.Message);
                MessageBox.Show(this, "操作失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RemoveScheme()
        {
            if (MessageBox.Show(this, "确定要删除本工具写入的小鹤双拼方案吗？", "确认",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(KeyPath, true))
                {
                    if (key != null && key.GetValue(SchemeName) != null)
                    {
                        key.DeleteValue(SchemeName, false);
                        Log("[删除] " + SchemeName);
                    }
                    else
                    {
                        Log("[跳过] 该方案本来就不存在。");
                    }
                }
                RefreshStatus();
            }
            catch (Exception ex)
            {
                Log("[异常] " + ex.Message);
                MessageBox.Show(this, "删除失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string ReadScheme()
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(KeyPath, false))
            {
                if (key == null) return null;
                return key.GetValue(SchemeName) as string;
            }
        }

        private void OpenSettings()
        {
            try
            {
                Process.Start("ms-settings:regionlanguage");
                Log("[打开] 语言与区域设置页");
            }
            catch
            {
                try
                {
                    Process.Start("control.exe", "/name Microsoft.Language");
                    Log("[打开] 控制面板语言设置");
                }
                catch (Exception ex)
                {
                    Log("[异常] 无法打开设置页：" + ex.Message);
                }
            }
        }

        private void Log(string text)
        {
            _log.AppendText(DateTime.Now.ToString("HH:mm:ss") + "  " + text + Environment.NewLine);
            _log.SelectionStart = _log.TextLength;
            _log.ScrollToCaret();
        }
    }
}
