using System;
using System.Collections.Generic;

namespace asp_login.Models;

public partial class TblMasterDisease
{
    public int DiseaseId { get; set; }

    public string? DiseaseName { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsDeleted { get; set; }
}
