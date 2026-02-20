namespace Builder_Report
{
    internal class PdfReportBuilder : IReportBuilder
    {
        private readonly Report _report = new();
        public void SetTitle(string title) => _report.Title = title;
        public void AddHeader() => _report.HasHeader = true;
        public void AddFooter() => _report.HasFooter = true;
        public void AddCharts() => _report.HasCharts = true;
        public void SetFormat(string format) => _report.Format = format;
        public Report Build() => _report;
    }
}
