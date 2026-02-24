using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace cbe_backend_2.Models;

[Table("CBEsWeight")]
public partial class CbesWeight
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("cbes_topic_id")]
    public int? CbesTopicId { get; set; }

    [Column("issue")]
    public string? Issue { get; set; }

    [Column("header_cbes_weight_id")]
    public int? HeaderCbesWeightId { get; set; }

    [Column("weight")]
    public double? Weight { get; set; }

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

    [ForeignKey("CbesTopicId")]
    [InverseProperty("CbesWeights")]
    public virtual CbesTopic? CbesTopic { get; set; }

    [ForeignKey("HeaderCbesWeightId")]
    [InverseProperty("InverseHeaderCbesWeight")]
    public virtual CbesWeight? HeaderCbesWeight { get; set; }

    [InverseProperty("HeaderCbesWeight")]
    public virtual ICollection<CbesWeight> InverseHeaderCbesWeight { get; set; } = new List<CbesWeight>();
}
