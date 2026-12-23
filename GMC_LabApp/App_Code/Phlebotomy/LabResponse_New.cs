using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
public class LabResponse_New
{
    public LabResponse_New()
    {
       
    }
    public Boolean ErrorStatus { get; set; }
    public String ErrorRemarks { get; set; }
    public DataTable dtResponse { get; set; }
    public Int64 retval { get; set; }
}