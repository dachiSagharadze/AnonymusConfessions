import React, { useState, useEffect } from "react";
import Posts from "./components/Posts";

const styles = {
  fullScreenWrapper: {
    display: "flex",
    justifyContent: "center",
    alignItems: "center",
    width: "100vw",
    height: "100vh",
    margin: 0,
    padding: 0,
    boxSizing: "border-box",
    fontFamily: "Arial, sans-serif",
    backgroundColor: "#fafafa",
    color: "#000", // Ensure text is black
  },
  container: {
    maxWidth: 900,
    width: "100%",
    padding: 20,
  },
  loginContainer: {
    maxWidth: 300,
    margin: "auto",
    padding: 20,
    border: "1px solid #ccc",
    borderRadius: 10,
    boxShadow: "0 4px 8px rgba(0,0,0,0.1)",
    backgroundColor: "white",
    color: "#000", // Black text
  },
  input: {
    width: "100%",
    marginBottom: 15,
    padding: 8,
    boxSizing: "border-box",
    borderRadius: 4,
    border: "1px solid #ccc",
  },
  loginButton: {
    width: "100%",
    padding: 10,
    cursor: "pointer",
    backgroundColor: "#007bff",
    color: "white",
    border: "none",
    borderRadius: 4,
  },
  logoutButton: {
    marginBottom: 20,
    padding: 8,
    cursor: "pointer",
    backgroundColor: "#dc3545",
    color: "white",
    border: "none",
    borderRadius: 4,
  },
};

export default function App() {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [token, setToken] = useState(localStorage.getItem("token") || null);
  const [error, setError] = useState(null);
  const [loading, setLoading] = useState(false);
  const [posts, setPosts] = useState([]);

  async function fetchPosts() {
    if (!token) return;
    setLoading(true);
    setError(null);
    try {
      const res = await fetch("http://localhost:5286/api/Post", {
        headers: { Authorization: `Bearer ${token}` },
      });
      if (!res.ok) throw new Error(`Failed to fetch posts: ${res.statusText}`);
      const data = await res.json();

      // Map the API data to include isLiked field (default false)
      const mappedPosts = data.map((post) => ({
        ...post,
        likesCount: post.likeCount ?? 0,
        isLiked: false, // or get from your backend if you have this info
      }));

      setPosts(mappedPosts);
    } catch (err) {
      setError(err.message);
    }
    setLoading(false);
  }

  useEffect(() => {
    fetchPosts();
  }, [token]);

  async function handleLogin(e) {
    e.preventDefault();
    setError(null);
    try {
      const response = await fetch("http://localhost:5286/api/User/Login", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ email, password }),
      });

      if (!response.ok) {
        const errText = await response.text();
        throw new Error(errText || "Login failed");
      }

      const data = await response.json();
      localStorage.setItem("token", data.token);
      setToken(data.token);
      setEmail("");
      setPassword("");
    } catch (err) {
      setError(err.message);
    }
  }

  function handleLogout() {
    localStorage.removeItem("token");
    setToken(null);
    setPosts([]);
    setError(null);
  }

  async function handleLike(postId) {
    const post = posts.find((p) => p.id === postId);
    if (post?.isLiked) return; // Already liked, do nothing

    try {
      const res = await fetch(`http://localhost:5286/api/Likes/${postId}/Like`, {
        method: "POST",
        headers: { Authorization: `Bearer ${token}` },
      });
      if (!res.ok) {
        const errMsg = await res.text();
        throw new Error(errMsg);
      }

      setPosts((prev) =>
        prev.map((p) =>
          p.id === postId
            ? { ...p, likesCount: (p.likesCount || 0) + 1, isLiked: true }
            : p
        )
      );
    } catch (err) {
      setError(err.message);
    }
  }

  async function handleDislike(postId) {
    const post = posts.find((p) => p.id === postId);
    if (!post?.isLiked) return; // Not liked yet, do nothing

    try {
      const res = await fetch(`http://localhost:5286/api/Likes/${postId}/Dislike`, {
        method: "POST",
        headers: { Authorization: `Bearer ${token}` },
      });

      if (!res.ok) {
        const msg = await res.text();
        if (msg.includes("You have not liked this post yet")) {
          // Ignore silently
          return;
        }
        throw new Error(msg);
      }

      setPosts((prev) =>
        prev.map((p) =>
          p.id === postId
            ? { ...p, likesCount: Math.max((p.likesCount || 1) - 1, 0), isLiked: false }
            : p
        )
      );
    } catch (err) {
      // Optionally handle error, or ignore silently
    }
  }

  if (!token) {
    return (
      <div style={styles.fullScreenWrapper}>
        <div style={styles.loginContainer}>
          <h2>Login</h2>
          <form onSubmit={handleLogin}>
            <label>
              Email:
              <input
                type="email"
                value={email}
                onChange={(e) => setEmail(e.target.value)}
                required
                style={styles.input}
              />
            </label>
            <label>
              Password:
              <input
                type="password"
                value={password}
                onChange={(e) => setPassword(e.target.value)}
                required
                style={styles.input}
              />
            </label>
            <button type="submit" style={styles.loginButton}>
              Login
            </button>
          </form>
          {error && <p style={{ color: "red" }}>Error: {error}</p>}
        </div>
      </div>
    );
  }

  return (
    <div style={styles.fullScreenWrapper}>
      <div style={styles.container}>
        <button onClick={handleLogout} style={styles.logoutButton}>
          Logout
        </button>
        <h2 style={{ textAlign: "center", color: "#003366" }}>Posts</h2>
        {loading && <p style={{ textAlign: "center" }}>Loading posts...</p>}
        {error && <p style={{ color: "red", textAlign: "center" }}>{error}</p>}

        <Posts posts={posts} onLike={handleLike} onDislike={handleDislike} />
      </div>
    </div>
  );
}
