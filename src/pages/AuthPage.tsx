import { useState } from "react";
import Login from "../components/Login";
import Register from "../components/Register";

export default function AuthPage() {
  //dynamic rendering
  const [isLogin, setIsLogin] = useState(true);

  const handleToggle = () => {
    setIsLogin((prev) => !prev);
  };

  return (
    <div>
      {isLogin ? <Login /> : <Register />}
      <div>
        <a onClick={handleToggle}>
          {isLogin
            ? "Don't have an account? Register"
            : "Already have an account? Login"}
        </a>
      </div>
    </div>
  );
}
