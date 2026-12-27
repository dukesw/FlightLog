using DukeSoftware.FlightLog.ApplicationCore.Entities;
using DukeSoftware.FlightLog.ApplicationCore.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace DukeSoftware.FlightLog.ApplicationCore.Specifications
{
    public class GetFlightsByAccountAndModelAndPilotPaged : GetFlightsByAccountAndModelAndPilot
    {
        public GetFlightsByAccountAndModelAndPilotPaged(int accountId, int modelId, int pilotId, int skip, int take) : base(accountId, modelId, pilotId)
        {
            ApplyPaging(skip, take);
        }
    }
}
