import { statusInfo, statusOrder } from '../utils/status';

export function Legend() {
  return (
    <section>
      <div className="space-x-3 flex">
        {statusOrder.map((key) => (
          <div key={key} className="flex items-center gap-2 text-sm text-slate-600">
            <span className={`h-2.5 w-2.5 rounded-full ${statusInfo[key].dot}`} />
            {statusInfo[key].label}
          </div>
        ))}
      </div>
    </section>
  );
}
