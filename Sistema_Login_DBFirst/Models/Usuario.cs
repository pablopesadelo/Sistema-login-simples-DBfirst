using System;
using System.Collections.Generic;

namespace Sistema_Login_DBFirst.Models;

public partial class Usuario
{
    public int Id { get; set; }

    public string NomeCompleto { get; set; } = null!;

    public string Email { get; set; } = null!;

    public byte[] SenhaHash { get; set; } = null!;

    public DateTime? CriadoEm { get; set; }
}
