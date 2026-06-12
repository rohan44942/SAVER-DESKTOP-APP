using MorningSavers.Forms;
using MorningSavers.Services;

namespace MorningSavers.Utilities;

public static class LayoutTestRunner
{
    private static readonly Size[] Resolutions =
    [
        new(1366, 768),
        new(1600, 900),
        new(1920, 1080),
        new(2560, 1440)
    ];

    private static readonly string[] Pages =
    [
        "Dashboard", "Habits", "Journal", "History", "Statistics", "Settings"
    ];

    public static int Run()
    {
        ApplicationConfiguration.Initialize();

        var outputDir = Path.Combine(AppContext.BaseDirectory, "layout-test-artifacts");
        Directory.CreateDirectory(outputDir);

        var data = new DataService();
        data.Initialize();

        var failures = 0;
        var report = new List<string>();

        foreach (var size in Resolutions)
        {
            using var form = new MainForm(data);
            form.StartPosition = FormStartPosition.Manual;
            form.Bounds = new Rectangle(100, 100, size.Width, size.Height);
            form.Show();
            form.PerformLayout();
            form.Refresh();
            Application.DoEvents();

            foreach (var page in Pages)
            {
                form.NavigateForTest(page);
                Application.DoEvents();
                form.Refresh();

                var violations = LayoutValidator.Validate(form);
                var fileName = $"{size.Width}x{size.Height}_{page}.png".Replace(':', '_');
                var imagePath = Path.Combine(outputDir, fileName);
                form.CaptureForTest(imagePath);

                if (violations.Count > 0)
                {
                    failures++;
                    report.Add($"{size.Width}x{size.Height} {page}: {violations.Count} violation(s)");
                    foreach (var violation in violations.Take(5))
                    {
                        report.Add($"  - {violation.Message} ({violation.Control.GetType().Name})");
                    }
                }
                else
                {
                    report.Add($"{size.Width}x{size.Height} {page}: OK");
                }
            }

            form.Hide();
        }

        var reportPath = Path.Combine(outputDir, "report.txt");
        File.WriteAllLines(reportPath, report);
        Console.WriteLine($"Layout test complete. Artifacts: {outputDir}");
        Console.WriteLine($"Failures: {failures}");
        foreach (var line in report)
        {
            Console.WriteLine(line);
        }

        return failures == 0 ? 0 : 1;
    }
}
