import { Link } from 'react-router-dom'

export default function BlogpostCard({ blogpost }) {
  return (
    <article className="kaart">
      <h2>{blogpost.titel}</h2>

      <Link to={`/blogposts/${blogpost.id}`}>Bekijk blogpost</Link>
    </article>
  )
}