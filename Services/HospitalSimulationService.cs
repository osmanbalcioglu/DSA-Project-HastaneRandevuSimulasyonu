using HastaneRandevuSimulasyonu.Data;
using HastaneRandevuSimulasyonu.DataStructures;
using HastaneRandevuSimulasyonu.Models;
using Microsoft.EntityFrameworkCore;

namespace HastaneRandevuSimulasyonu.Services
{
    public class HospitalSimulationService
    {
        private readonly AppDbContext _context;
        private readonly WaitlistQueue _waitlistQueue = new();
        private readonly OperationHistory _history;

        public HospitalSimulationService(AppDbContext context, OperationHistory history)
        {
            _context = context;
            _history = history;
        }

        public List<OperationLog> GetOperationSnapshot() => _history.Snapshot();

        public WaitlistQueue GetWaitlistQueueForDoctor(int doctorId, DateTime slotStartTime)
        {
            var queue = new WaitlistQueue();
            var entries = _context.WaitlistEntries
                .Include(w => w.Patient)
                    .ThenInclude(p => p!.User)
                .Where(w => w.DoctorId == doctorId && w.SlotStartTime == slotStartTime && !w.IsOfferSent)
                .OrderBy(w => w.CreatedAt)
                .ThenBy(w => w.Id)
                .ToList();

            foreach (var entry in entries)
            {
                queue.Enqueue(entry);
            }

            return queue;
        }

        public AvlTree<(DateTime, int), Appointment> BuildAppointmentAvlTree(int? doctorId = null)
        {
            var tree = new AvlTree<(DateTime, int), Appointment>();
            var query = _context.Appointments
                .Include(a => a.Patient).ThenInclude(p => p!.User)
                .Include(a => a.Doctor).ThenInclude(d => d!.User)
                .Include(a => a.Department)
                .AsQueryable();

            if (doctorId.HasValue)
            {
                query = query.Where(a => a.DoctorId == doctorId.Value);
            }

            foreach (var appt in query.ToList())
            {
                tree.Insert((appt.AppointmentDateTime, appt.Id), appt);
            }

            return tree;
        }

        public HospitalGraph BuildHospitalGraph()
        {
            var graph = new HospitalGraph();
            var locations = _context.HospitalLocations.ToList();
            var connections = _context.HospitalConnections
                .Include(c => c.FromLocation)
                .Include(c => c.ToLocation)
                .ToList();

            foreach (var loc in locations)
            {
                graph.AddLocation(loc.Code);
            }

            foreach (var conn in connections)
            {
                if (conn.FromLocation != null && conn.ToLocation != null)
                {
                    graph.AddUndirectedEdge(conn.FromLocation.Code, conn.ToLocation.Code, conn.DistanceMeters);
                }
            }

            return graph;
        }

        public void RecordOperation(string actionType, string description)
        {
            _history.Record(actionType, description);
        }

        public OperationLog? UndoLastOperation()
        {
            return _history.Undo();
        }
    }
}