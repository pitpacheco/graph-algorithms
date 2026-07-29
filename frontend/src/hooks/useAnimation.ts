import {useEffect, useRef, useState} from "react";
import type { AnimationFrame } from "../models/AnimationFrame";
import { useGraphContext } from "../context/GraphContext";

export function useAnimation() {
    const [frames, setFrames] = useState<AnimationFrame[]>([]);
    const [currentFrameIndex, setCurrentFrameIndex] = useState(0);
    const [isPlaying, setIsPlaying] = useState(false);
    const timer = useRef<number | null>(null);
    const [speed, setSpeed] = useState(700);
    const {setNodeStates} = useGraphContext();
    
    function load(animationFrames: AnimationFrame[]){
        setFrames(animationFrames);
        setCurrentFrameIndex(0);
    }

    function play() {
        if (frames.length === 0)
            return;
        
        setIsPlaying(true);
    }

    function pause() {
        setIsPlaying(false);
    }

    function stop() {
        setIsPlaying(false);
        setCurrentFrameIndex(0);
    }
    function next(){
        setCurrentFrameIndex(currentIndex =>
            Math.min(currentIndex +1, frames.length -1)
        );
    }

    function previous() {
        setCurrentFrameIndex(currentIndex =>
            Math.max(currentIndex -1, 0)
        );
    }
    const currentFrame = frames[currentFrameIndex];
    useEffect(()=> {
        if(!currentFrame)
            return;
        setNodeStates(currentFrame.nodeStates);
    },[currentFrame, setNodeStates]);

    useEffect(()=> {
        if (!isPlaying)
            return;
        timer.current = window.setInterval(()=> {
            setCurrentFrameIndex(currentIndex => {
                if (currentIndex >=frames.length -1){
                    setIsPlaying(false);
                    return currentIndex;
                }
                return currentIndex +1;
            });
        }, speed);
        return () => {
            if (timer.current !== null)
                clearInterval(timer.current);
        };
    },[isPlaying, frames, speed]);

    
    return {
        frames,
        currentFrameIndex,
        currentFrame: currentFrame,
        isPlaying,
        load,
        play,
        pause,
        stop,
        next,
        previous,
        speed,
        setSpeed,
    }
}