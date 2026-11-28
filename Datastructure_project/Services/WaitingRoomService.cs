using Datastructure_project.DataStructures;
using Datastructure_project.Models;

namespace Datastructure_project.Services;

public class WaitingRoomService
{
    private List<QueueEntry> waitingQueue;
    private MinHeap smartQueue;

    public WaitingRoomService(List<QueueEntry> savedQueue)
    {
        waitingQueue = savedQueue;
        smartQueue = CreateSmartQueue();
    }

    public bool AddPatientToQueue(Patient patient, Priority priority)
    {
        for (int i = 0; i < waitingQueue.Count; i++)
        {
            if (waitingQueue[i].NationalId == patient.NationalId)
            {
                return false;
            }
        }

        QueueEntry entry = new QueueEntry();
        entry.NationalId = patient.NationalId;
        entry.PatientName = patient.Name;
        entry.Priority = priority;
        entry.ArrivalTime = DateTime.Now;

        waitingQueue.Add(entry);
        smartQueue.Add(entry);
        return true;
    }

    // ترتيب الانتظار للعرض فقط (بنعمل heap مؤقت عشان الـ heap الأساسي ميتأثرش)
    public List<QueueEntry> GetQueueInOrder()
    {
        MinHeap tempQueue = CreateSmartQueue();
        List<QueueEntry> result = new List<QueueEntry>();

        while (tempQueue.Count > 0)
        {
            QueueEntry? entry = tempQueue.RemoveMin();

            if (entry != null)
            {
                result.Add(entry);
            }
        }

        return result;
    }

    public QueueEntry? CallNextPatient()
    {
        QueueEntry? nextPatient = smartQueue.RemoveMin();

        if (nextPatient == null)
        {
            return null;
        }

        waitingQueue.Remove(nextPatient);

        return nextPatient;
    }

    public void RemovePatientFromQueue(string nationalId)
    {
        for (int i = 0; i < waitingQueue.Count; i++)
        {
            if (waitingQueue[i].NationalId == nationalId)
            {
                waitingQueue.RemoveAt(i);

                // الحذف من النص مش بيتعمل في الـ heap، فبنبنيه من جديد
                smartQueue = CreateSmartQueue();
                return;
            }
        }
    }

    private MinHeap CreateSmartQueue()
    {
        MinHeap heap = new MinHeap();

        for (int i = 0; i < waitingQueue.Count; i++)
        {
            heap.Add(waitingQueue[i]);
        }

        return heap;
    }
}
