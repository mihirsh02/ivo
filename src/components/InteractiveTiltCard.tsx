import { useState, type ReactNode } from 'react';
import { motion, useReducedMotion } from 'motion/react';

interface InteractiveTiltCardProps {
  children: ReactNode;
  className?: string;
  delay?: number;
}

export default function InteractiveTiltCard({
  children,
  className = '',
  delay = 0,
}: InteractiveTiltCardProps) {
  const shouldReduceMotion = useReducedMotion();
  const [tilt, setTilt] = useState({ rotateX: 0, rotateY: 0 });

  const handleMouseMove = (e: React.MouseEvent<HTMLDivElement>) => {
    if (shouldReduceMotion) return;
    const rect = e.currentTarget.getBoundingClientRect();
    const x = (e.clientX - rect.left) / rect.width - 0.5;
    const y = (e.clientY - rect.top) / rect.height - 0.5;
    setTilt({ rotateX: -y * 8, rotateY: x * 8 });
  };

  const handleMouseLeave = () => {
    setTilt({ rotateX: 0, rotateY: 0 });
  };

  return (
    <motion.div
      initial={shouldReduceMotion ? false : { opacity: 0.9, y: 28, scale: 0.97 }}
      whileInView={{ opacity: 1, y: 0, scale: 1 }}
      viewport={{ once: true, amount: 0.15 }}
      transition={{ duration: 0.45, delay, ease: [0.22, 1, 0.36, 1] }}
      onMouseMove={handleMouseMove}
      onMouseLeave={handleMouseLeave}
      animate={shouldReduceMotion ? undefined : tilt}
      style={{ transformPerspective: 1000 }}
      className={`glass-panel transition-colors hover:border-[#6d5dfc]/40 ${className}`}
    >
      {children}
    </motion.div>
  );
}
