using System;
using System.Collections.Generic;

namespace InventarisWeb.Models;

public partial class Barang
{
    public int IdBarang { get; set; }

    public string NamaBarang { get; set; } = null!;

    public string Kategori { get; set; } = null!;

    public int Stok { get; set; }

    public DateTime TanggalInput { get; set; }

    public virtual ICollection<BarangKeluar> BarangKeluars { get; set; } = new List<BarangKeluar>();

    public virtual ICollection<BarangMasuk> BarangMasuks { get; set; } = new List<BarangMasuk>();
}
