using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace cbe_backend_2.Models;
public partial class CbesTopicCreateRequest
{    
    public int Id { get; set; }
    public string? TopicEn { get; set; }
    public string? TopicTh { get; set; }
    public string? Acronym { get; set; }

    public virtual ICollection<CbesWeight> CbesWeights { get; set; } = new List<CbesWeight>();
}
