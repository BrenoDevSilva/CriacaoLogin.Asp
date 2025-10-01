using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CandidatosModel
{
    [Table("USUARIOS_TESTE")] // nome da tabela no Oracle
    public class UsuarioModel
    {
        [Key]
        [Column("ID", TypeName = "RAW(16)")]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [Column("NOME", TypeName = "NVARCHAR2(80)")]

        [MaxLength(80)]
        public string Nome { get; set; } = default!;

        [Required]
        [Column("USERNAME", TypeName = "NVARCHAR2(60)")]

        [MaxLength(60)]
        public string Username { get; set; } = default!;

        [Required]  
        [Column("SenhaFraca", TypeName = "NVARCHAR2(2000)")]
        [MaxLength(2000)]
        public string SenhaFraca { get; set; } = default!;

        [Required]
        [Column("PASSWORDHASH", TypeName = "NVARCHAR2(2000)")]
        [MaxLength(2000)]
        public string PasswordHash { get; set; } = default!;

        [Column("ROLE", TypeName = "NVARCHAR2(30)")]

        [MaxLength(30)]
        public string Role { get; set; } = "User";

        [Required]
        [Column("CREATEDAT", TypeName = "TIMESTAMP(7)")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        [Column("ATIVO", TypeName = "NUMBER(1)")]
        public bool Ativo { get; set; } = true;
    }
}

