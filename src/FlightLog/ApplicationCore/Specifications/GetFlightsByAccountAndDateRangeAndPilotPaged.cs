using DukeSoftware.FlightLog.ApplicationCore.Entities;
using DukeSoftware.FlightLog.ApplicationCore.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace DukeSoftware.FlightLog.ApplicationCore.Specifications
{
    public class GetFlightsByAccountAndDateRangeAndPilotPaged : GetFlightsByAccountAndDateRangeAndPilot
    {
        public GetFlightsByAccountAndDateRangeAndPilotPaged(int accountId, DateTime startDate, DateTime endDate, int pilotId, int skip, int take)
            : base(accountId, startDate, endDate, pilotId)
        {
            ApplyPaging(skip, take);
        }
    }
}
