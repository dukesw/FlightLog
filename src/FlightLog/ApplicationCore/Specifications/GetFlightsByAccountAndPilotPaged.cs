using DukeSoftware.FlightLog.ApplicationCore.Entities;
using DukeSoftware.FlightLog.ApplicationCore.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace DukeSoftware.FlightLog.ApplicationCore.Specifications
{
    public class GetFlightsByAccountAndPilotPaged : GetFlightsByAccountAndPilot
    {
        public GetFlightsByAccountAndPilotPaged(int accountId, int pilotId, int skip, int take) : base(accountId, pilotId)
        {
            ApplyPaging(skip, take);
        }
    }
}
