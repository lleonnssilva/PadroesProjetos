namespace Builder_Report
{
    public interface IReportBuilder
    {
        void SetTitle(string title);
        void AddHeader();
        void AddFooter();
        void AddCharts();
        void SetFormat(string format);
        Report Build();
    }
}
