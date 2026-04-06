namespace EfCoreExample.Domain.Shipments;

public sealed class Shipment
{
    public Guid Id { get; private set; }
    public string Status { get; private set; }
    public string No { get; private set; }
    public DateTime Eta { get; private set; }
    public DateTime? Ata { get; private set; }

    public Shipment(DateTime eta, string no)
    {
        if (eta < DateTime.UtcNow.Date)
            throw new ArgumentException("Tahmini varış süresi geçmiş bir tarih olamaz.");

        if (string.IsNullOrWhiteSpace(no))
            throw new ArgumentException("Kargo numarası boş olamaz.");

        Id = Guid.NewGuid();
        Status = "Oluşturuldu";
        No = no;
        Eta = eta;
    }

    public void Complete()
    {
        if (Status == "Tamamalandı")
            return;

        if (Status == "iptal edildi")
            throw new InvalidOperationException("İptal edilmiş bir kargo tamamlanamaz.");

        Status = "tamamlandı";
        Ata = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status == "Tamamlandı")
            throw new InvalidOperationException("Teslim edilmiş kargo iptal edilemez.");

        Status = "iptal edildi";
    }

    public bool IsDelayed => Status != "Completed" && DateTime.UtcNow > Eta;
    public void UpdateEta(DateTime newEta)
    {
        if (Status == "Tamamlandı" || Status == "İptal edildi")
            throw new InvalidOperationException("Tamamlanmış veya iptal edilmiş kargonun tarihi değiştirilemez.");

        if (newEta < DateTime.UtcNow.Date)
            throw new ArgumentException("Yeni tarih geçmiş bir zaman olamaz.");

        Eta = newEta;
    }
    public sealed record UpdateShipmentRequestInput(Guid Id, DateTime NewEta);
}