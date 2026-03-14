import { useEffect, useState } from "react";
import Heading from "./components/Heading";
import BowlerTable from "./components/BowlerTable";
import type { Bowler } from "./types/Bowler";

function App() {
  const [bowlers, setBowlers] = useState<Bowler[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const fetchBowlers = async () => {
      try {
        const response = await fetch("https://localhost:7030/api/bowlers");
        if (!response.ok) {
          throw new Error(`HTTP error ${response.status}`);
        }
        const data: Bowler[] = await response.json();
        setBowlers(data);
      } catch (err: any) {
        setError(err.message ?? "Error fetching bowlers");
      } finally {
        setLoading(false);
      }
    };

    fetchBowlers();
  }, []);

  if (loading) {
    return <p>Loading bowlers...</p>;
  }

  if (error) {
    return <p>Error: {error}</p>;
  }

  return (
    <div>
      <Heading />
      <BowlerTable bowlers={bowlers} />
    </div>
  );
}

export default App;
