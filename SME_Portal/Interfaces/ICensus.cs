using SME_Portal.Dtos.Census;

namespace SME_Portal.Interfaces
{
    public interface ICensus
    {
        Task<byte[]> DownloadCensusList(string PolicyCode);
        Task<List<DataOfCensus>> GetCensusList(string PolicyCode);
    }
}
