import type { Bowler } from "../types/Bowler";

type Props = {
  bowlers: Bowler[];
};

const BowlerTable = ({ bowlers }: Props) => {
  return (
    <table>
      <thead>
        <tr>
          <th>Bowler Name</th>
          <th>Team</th>
          <th>Address</th>
          <th>City</th>
          <th>State</th>
          <th>Zip</th>
          <th>Phone</th>
        </tr>
      </thead>
      <tbody>
        {bowlers.map((b) => (
          <tr key={b.bowlerId}>
            <td>
              {b.bowlerFirstName}{" "}
              {b.bowlerMiddleInit ? b.bowlerMiddleInit + " " : ""}
              {b.bowlerLastName}
            </td>
            <td>{b.teamName}</td>
            <td>{b.bowlerAddress}</td>
            <td>{b.bowlerCity}</td>
            <td>{b.bowlerState}</td>
            <td>{b.bowlerZip}</td>
            <td>{b.bowlerPhoneNumber}</td>
          </tr>
        ))}
      </tbody>
    </table>
  );
};

export default BowlerTable;
