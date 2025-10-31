using System;
using System.Collections.Generic;

namespace asp_login.Models;

public partial class TblPatientDiseasesMapping
{
    public int MappingId { get; set; }

    public int? UserId { get; set; }

    public int? DiseaseId { get; set; }
}
