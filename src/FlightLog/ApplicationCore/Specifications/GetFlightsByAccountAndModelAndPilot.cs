using DukeSoftware.FlightLog.ApplicationCore.Entities;
using DukeSoftware.FlightLog.ApplicationCore.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace DukeSoftware.FlightLog.ApplicationCore.Specifications
{
    public class GetFlightsByAccountAndModelAndPilot : BaseSpecification<Flight>
    {
        public GetFlightsByAccountAndModelAndPilot(int accountId, int modelId, int pilotId) : base(x => x.AccountId == accountId && x.ModelId == modelId && x.PilotId == pilotId)
        {
            Includes.Add(f => f.Field);
            Includes.Add(f => f.Model);
            Includes.Add(f => f.Battery);
            Includes.Add(f => f.MediaLinks);
            Includes.Add(f => f.Pilot);
            ApplyOrderBy(x => x.Date);
        }
    }
}
