namespace Builder_Report
{
    public class FluentReportBuilder
    {
        private readonly Report _report = new();
        public FluentReportBuilder WithTitle(string title)
        {
            _report.Title = title;
            return this;
        }
        public FluentReportBuilder WithHeader()
        {

            _report.HasHeader = true;
            return this;
        }
        public FluentReportBuilder WithFooter()
        {
            _report.HasFooter = true;
            return this;
        }
        public Report Build()
        {
            Console.WriteLine($"{ _report.Title}");
            return _report;
        }
    }
}
