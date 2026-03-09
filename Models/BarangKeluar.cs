using System;
using System.Collections.Generic;

namespace InventarisWeb.Models;

public partial class BarangKeluar
{
    public int IdKeluar { get; set; }

    public int IdBarang { get; set; }

    public int Jumlah { get; set; }

    public DateTime Tanggal { get; set; }

    public virtual Barang IdBarangNavigation { get; set; } = null!;
}
