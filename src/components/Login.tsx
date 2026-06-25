import "./Login.css";

export default function Login() {
  return (
    <>
      <h1>Login Account</h1>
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
          <div>
            <button className="btn" type="submit">
              Login
            </button>
          </div>
        </form>
      </div>
    </>
  );
}
