import './RoleSelector.css'

export default function RoleSelector({ roles, selectedRoleId, onSelect }) {
  return (
    <div className="role-selector">
      <label className="role-selector__label" htmlFor="role-select">
        מה התפקיד הנוכחי שלך?
      </label>
      <select
        id="role-select"
        className="role-selector__select"
        value={selectedRoleId}
        onChange={(e) => onSelect(e.target.value)}
      >
        <option value="" disabled>
          בחר/י תפקיד
        </option>
        {roles.map((role) => (
          <option key={role.id} value={role.id}>
            {role.name}
          </option>
        ))}
      </select>
    </div>
  )
}
