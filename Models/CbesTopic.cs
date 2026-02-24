using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace cbe_backend_2.Models;

[Table("CBEsTopic")]
public partial class CbesTopic
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("topic_en")]
    public string? TopicEn { get; set; }

    [Column("topic_th")]
    public string? TopicTh { get; set; }

    [Column("acronym")]
    public string? Acronym { get; set; }

    [Column("create_by")]
    public int? CreateBy { get; set; }

    [Column("update_by")]
    public int? UpdateBy { get; set; }

    [Column("create_date", TypeName = "datetime")]
    public DateTime? CreateDate { get; set; }

    [Column("update_date", TypeName = "datetime")]
    public DateTime? UpdateDate { get; set; }

    [Column("is_delete")]
    public bool? IsDelete { get; set; }

    [Column("is_last_delete")]
    public bool? IsLastDelete { get; set; }

    [InverseProperty("CbesTopic")]
    public virtual ICollection<CbesWeight> CbesWeights { get; set; } = new List<CbesWeight>();
}
