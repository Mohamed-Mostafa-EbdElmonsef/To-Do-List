import { useState } from "react";
import { Search } from "lucide-react";

export default function DateSearch() {
  const [date, setDate] = useState("");

  const handleSearch = () => {
    if (!date) return;
    console.log("Searching for date:", date);
    alert(`Searching for: ${date}`);
  };

  return (
    <div className="min-h-[200px] w-full flex items-center justify-center bg-neutral-50 p-8">
      <div className="flex items-end gap-2">
        <div className="flex flex-col gap-1">
          <label className="text-xs font-medium text-neutral-500 tracking-wide">
            Date
          </label>
          <input
            type="date"
            value={date}
            onChange={(e) => setDate(e.target.value)}
            className="h-11 rounded-lg border border-neutral-300 bg-white px-3 text-sm text-neutral-800 focus:outline-none focus:ring-2 focus:ring-neutral-800 focus:border-transparent"
          />
        </div>

        <button
          onClick={handleSearch}
          disabled={!date}
          className="h-11 flex items-center gap-2 rounded-lg bg-neutral-900 px-4 text-sm font-medium text-white transition-colors hover:bg-neutral-700 disabled:bg-neutral-300 disabled:cursor-not-allowed"
        >
          <Search size={16} />
          Search
        </button>
      </div>
    </div>
  );
}
