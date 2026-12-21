using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using MediaPortal.Configuration;
using MediaPortal.GUI.Library;
using MediaPortal.Profile;

namespace MuShStopper
{
  public class Plugin : IPlugin, ISetupForm
  {
    private const string Section = "mushstopper";
    internal static List<string> LoadProcesses()
    {
      var list = new List<string>();
      using (var xml = new Settings(Config.GetFile(Config.Dir.Config, "MediaPortal.xml")))
      {
        foreach (string p in xml.GetValueAsString(Section, "processes", "").Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries))
        {
          string name = p.Trim();
          if (name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) name = name.Substring(0, name.Length - 4);
          if (name.Length > 0 && !list.Contains(name)) list.Add(name);
        }
      }
      return list;
    }
    internal static void SaveProcesses(List<string> processes)
    {
      using (var xml = new Settings(Config.GetFile(Config.Dir.Config, "MediaPortal.xml")))
      {
        xml.SetValue(Section, "processes", string.Join(";", processes.ToArray()));
      }
    }
    public void Start() { Log.Debug("MuSh-Stopper: started"); }
    public void Stop()
    {
      foreach (string name in LoadProcesses())
      {
        try
        {
          var procs = Process.GetProcessesByName(name);
          foreach (var p in procs)
          {
            try
            {
              int id = p.Id;
              p.Kill();
              Log.Info("MuSh-Stopper: stopped process {0} (pid {1})", name, id);
            }
            catch (Exception ex) { Log.Error("MuSh-Stopper: stop {0} (pid {1}) failed: {2}", name, p.Id, ex.Message); }
            finally { p.Dispose(); }
          }
        }
        catch (Exception ex) { Log.Error("MuSh-Stopper: enumerate {0} failed: {1}", name, ex.Message); }
      }
    }
    public string PluginName() { return "MuSh-Stopper"; }
    public string Description() { return "Stops configured external applications (e.g. MultiShortcut targets) when MediaPortal exits"; }
    public string Author() { return "frixy; clean-room MediaPortal 1.39 rebuild by gheitmann"; }
    public void ShowPlugin() { using (var f = new ConfigForm()) f.ShowDialog(); }
    public bool CanEnable() { return true; }
    public bool DefaultEnabled() { return true; }
    public bool HasSetup() { return true; }
    public int GetWindowId() { return -1; }
    public bool GetHome(out string strButtonText, out string strButtonImage, out string strButtonImageFocus, out string strPictureImage)
    {
      strButtonText = strButtonImage = strButtonImageFocus = strPictureImage = string.Empty;
      return false;
    }
  }
  internal class ConfigForm : Form
  {
    private ListBox list = new ListBox();
    private TextBox name = new TextBox();
    public ConfigForm()
    {
      Text = "MuSh-Stopper setup";
      Size = new Size(520, 330);
      StartPosition = FormStartPosition.CenterScreen;
      list.SetBounds(12, 12, 480, 190);
      name.SetBounds(120, 214, 220, 24);
      var l = new Label { Text = "Process name:", Left = 12, Top = 218, Width = 100 };
      var add = new Button { Text = "Add", Left = 350, Top = 214, Width = 80 };
      var del = new Button { Text = "Remove", Left = 350, Top = 246, Width = 80 };
      var ok = new Button { Text = "OK", Left = 320, Top = 278, Width = 80, DialogResult = DialogResult.OK };
      var cancel = new Button { Text = "Cancel", Left = 410, Top = 278, Width = 80, DialogResult = DialogResult.Cancel };
      add.Click += delegate
      {
        string n = name.Text.Trim();
        if (n.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) n = n.Substring(0, n.Length - 4);
        if (n.Length > 0 && !list.Items.Contains(n)) list.Items.Add(n);
        name.Text = "";
      };
      del.Click += delegate { if (list.SelectedIndex >= 0) list.Items.RemoveAt(list.SelectedIndex); };
      Controls.AddRange(new Control[] { list, l, name, add, del, ok, cancel });
      AcceptButton = ok; CancelButton = cancel;
      foreach (var p in Plugin.LoadProcesses()) list.Items.Add(p);
    }
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
      if (DialogResult == DialogResult.OK)
      {
        var items = new List<string>();
        foreach (string s in list.Items) items.Add(s);
        Plugin.SaveProcesses(items);
      }
      base.OnFormClosing(e);
    }
  }
}
