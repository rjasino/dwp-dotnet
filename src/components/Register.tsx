import "./Register.css";

export default function Register() {
  return (
    <>
      <h1>Create an Account</h1>
      <div className="card">
        <form>
          <div className="group-field">
            <label id="email" htmlFor="email">
              Email:{" "}
            </label>
            <input
              id="email"
              name="email"
              type="text"
              placeholder="Enter email"
            />
          </div>
          <div className="group-field">
            <label id="password" htmlFor="password">
              Password:{" "}
            </label>
            <input
              id="password"
              name="password"
              type="password"
              placeholder="Enter password"
            />
          </div>
          <div className="group-field">
            <label id="confirm_password" htmlFor="confirm_password">
              Confirm Password:{" "}
            </label>
            <input
              id="confirm_password"
              name="confirm_password"
              type="password"
              placeholder="Enter Confirm Password"
            />
          </div>
          <div>
            <button className="btn" type="submit">
              Register
            </button>
            <button className="btn-cancel" type="button">
              Back
            </button>
          </div>
        </form>
      </div>
    </>
  );
}
