import React from "react";

export default function Posts({ posts, onLike, onDislike }) {
  if (!posts || posts.length === 0) {
    return <p style={{ textAlign: "center", color: "#000" }}>No posts available.</p>;
  }

  return (
    <div>
      {posts.map((post) => (
        <div
          key={post.id}
          style={{
            border: "1px solid #ccc",
            borderRadius: 8,
            padding: 15,
            marginBottom: 15,
            backgroundColor: "#fff",
            color: "#000",
            boxShadow: "0 2px 4px rgba(0,0,0,0.05)",
          }}
        >
          <h4>{post.title || "Untitled Post"}</h4>
          <p>{post.content}</p>
          <div style={{ display: "flex", gap: 10 }}>
            <button
              onClick={() => onLike(post.id)}
              style={{
                backgroundColor: post.isLiked ? "#007bff" : "#eee",
                color: post.isLiked ? "#fff" : "#000",
                border: "none",
                padding: "5px 10px",
                borderRadius: 4,
                cursor: "pointer",
              }}
            >
              👍 {post.likesCount || 0}
            </button>
            <button
              onClick={() => onDislike(post.id)}
              disabled={!post.isLiked}
              style={{
                backgroundColor: post.isLiked ? "#eee" : "#ccc",
                color: "#000",
                border: "none",
                padding: "5px 10px",
                borderRadius: 4,
                cursor: post.isLiked ? "pointer" : "not-allowed",
              }}
            >
              👎
            </button>
          </div>
        </div>
      ))}
    </div>
  );
}
